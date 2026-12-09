using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DungeoHero.TwoD {
    public sealed class DungeonScore2D : MonoBehaviour {
        public enum Effect {
            Bell, SwampBell, Paper, Cloth, Chest, Stone, Metal, Gate, Key, Water, Rune, Potion,
            Toy, Bucket, Crate, Satchel, Herbs, Vial, Tablet, Seal, WeightLift, WeightSet,
            Lever, Valve, WoodDoor, Winch, BridgeSettle, GateClose, FloorCrack, ThroneFall, ThroneLanding
        }

        static readonly Dictionary<string,string> LocationTracks=new Dictionary<string,string> {
            {"MainMenu240","MenuLyric"}, {"DungeoHero2D","Menu"}, {"Village2D","Village"},
            {"AshVillage2D","AshVillage"}, {"ForestRoad2D","ForestRoad"},
            {"LightForest2D","LightForest"}, {"SwampMarsh2D","Swamp"},
            {"DarkForest2D","DarkForest"}, {"CastleCourtyard2D","Courtyard"},
            {"ThroneHall2D","Throne"}, {"DungeonDepths2D","DungeonDepths"},
            {"CastleField2D","CastleField"}, {"AmberVault","Dungeon"}
        };

        static DungeonScore2D instance;
        readonly AudioSource[] music=new AudioSource[2];
        readonly float[] musicFade=new float[2];
        readonly bool[] pausedForCombat=new bool[2];
        readonly Dictionary<Effect,AudioClip> effects=new Dictionary<Effect,AudioClip>();
        readonly AudioSource[] bells=new AudioSource[3];
        AudioSource foley;
        string track;
        int foreground=-1,sceneHandle;
        float combatQuietUntil;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install() {
            if(instance)return;
            var root=new GameObject("Dungeon Hero music and effects");
            DontDestroyOnLoad(root);
            instance=root.AddComponent<DungeonScore2D>();
        }

        void Awake() {
            for(int i=0;i<music.Length;i++){
                music[i]=CreateSource(true);
            }
            foley=CreateSource(false);
            for(int i=0;i<bells.Length;i++){
                bells[i]=CreateSource(false);
                bells[i].pitch=Mathf.Pow(2,i*3f/12);
            }
        }

        AudioSource CreateSource(bool loop) {
            var source=gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;
            source.loop=loop;
            source.volume=loop?0:GameMenu240.EffectsGain;
            source.spatialBlend=0;
            return source;
        }

        public static void Play(Effect effect,float gain=.55f) {
            if(!instance)return;
            var clip=instance.GetEffect(effect);
            if(clip)instance.foley.PlayOneShot(clip,gain);
        }

        internal static void PlaySceneEffect(AudioSource source,Effect effect) {
            if(!instance)return;
            var clip=instance.GetEffect(effect);
            if(!clip)return;
            source.clip=clip;
            source.Play();
        }

        public static void RingBell(int note,bool swamp=false) {
            if(!instance)return;
            var clip=instance.GetEffect(swamp?Effect.SwampBell:Effect.Bell);
            if(!clip)return;
            // Keep the three puzzle bells distinguishable without retuning a ringing clip.
            instance.bells[Mathf.Clamp(note,0,2)].PlayOneShot(clip,.62f);
        }

        AudioClip GetEffect(Effect effect) {
            if(!effects.TryGetValue(effect,out var clip)){
                clip=Resources.Load<AudioClip>("Score/Effects/"+effect);
                effects.Add(effect,clip);
            }
            return clip;
        }

        void Update() {
            var scene=SceneManager.GetActiveScene();
            if(scene.handle!=sceneHandle){
                sceneHandle=scene.handle;
                combatQuietUntil=0;
            }
            var game=Dungeo2DGame.Instance;
            if(game&&game.gameObject.scene!=scene)game=null;
            string desired=TrackFor(scene.name,game);
            if(track!=desired){
                combatQuietUntil=0;
                ChangeTrack(desired);
            }

            bool exploration=game&&track!=null&&LocationTracks.TryGetValue(scene.name,out var location)&&track==location;
            if(exploration&&HasNearbyFight(game))combatQuietUntil=Time.time+1.5f;
            bool combatQuiet=exploration&&Time.time<combatQuietUntil;

            float volume=(exploration||!game) ? .28f : .38f;
            if(game&&game.State==Dungeo2DGame.GameState.Paused)volume=.13f;
            else if(track=="ThroneTension")volume=game.Throne.State==ThroneScene2D.Stage.Dialogue
                ? Mathf.Lerp(.18f,.33f,game.Throne.DialogueProgress) : .36f;
            else if(track=="DungeonDepths")volume=.28f;
            else if(game&&!game.Running)volume*=.66f;

            bool throneSilence=game&&game.Throne&&track==null;
            float musicGain=GameMenu240.MusicGain;
            for(int i=0;i<music.Length;i++){
                var source=music[i];
                bool foregroundTrack=i==foreground;
                float target=foregroundTrack&&!combatQuiet?volume:0;
                if(target>0&&pausedForCombat[i]){
                    source.UnPause();
                    pausedForCombat[i]=false;
                }
                float speed=throneSilence?1.6f:combatQuiet?.64f:target>musicFade[i]?.23f:.34f;
                musicFade[i]=Mathf.MoveTowards(musicFade[i],target,Time.unscaledDeltaTime*speed);
                source.volume=musicFade[i]*musicGain;
                if(musicFade[i]>0||!source.clip)continue;
                if(!foregroundTrack){
                    ReleaseClip(source);
                    pausedForCombat[i]=false;
                }else if(combatQuiet&&!pausedForCombat[i]){
                    source.Pause();
                    pausedForCombat[i]=true;
                }
            }
            float effectsGain=GameMenu240.EffectsGain;
            foley.volume=effectsGain;
            foreach(var bell in bells)bell.volume=effectsGain;
        }

        static bool HasNearbyFight(Dungeo2DGame game) {
            if(!game.Running||!game.Hero||!game.Hero.Alive)return false;
            Vector2 hero=game.Hero.transform.position;
            foreach(var enemy in game.Enemies){
                if(!game.CanEnemyFight(enemy)||enemy.Boss||enemy.Redcliff||!enemy.isActiveAndEnabled)continue;
                Vector2 distance=(Vector2)enemy.transform.position-hero;
                if(Mathf.Abs(distance.y)>2f)continue;
                float x=Mathf.Abs(distance.x);
                if((x<4.2f&&enemy.Engaged)||(x<8f&&(enemy.Warning||enemy.Striking)))return true;
            }
            return false;
        }

        static string TrackFor(string scene,Dungeo2DGame game) {
            if(scene==GameMenu240.SceneName&&GameMenu240.Instance&&GameMenu240.Instance.DoomMenuActive)
                return "MenuAfterDoom";
            LocationTracks.TryGetValue(scene,out var location);
            if(!game)return location;
            if(game.State==Dungeo2DGame.GameState.Lost)return "Doom";

            if(game.Throne&&game.Throne.Ready){
                var stage=game.Throne.State;
                if(stage>=ThroneScene2D.Stage.Aftermath)return "DungeonDepths";
                if(stage>=ThroneScene2D.Stage.Cracking)return null;
                if(stage>=ThroneScene2D.Stage.Dialogue)return "ThroneTension";
            }

            if(game.Field){
                var field=game.Field;
                if(field.Finale&&field.Finale.Active){
                    switch(field.Finale.State){
                        case FinaleChapter230.Stage.Rescue:
                        case FinaleChapter230.Stage.Hope:return "Hope";
                        case FinaleChapter230.Stage.Descent:
                        case FinaleChapter230.Stage.Battle:return "Dragon";
                        case FinaleChapter230.Stage.Defeat:
                        case FinaleChapter230.Stage.Doom:return "Doom";
                    }
                }
                if(field.State==FieldChapter170.Stage.Fight)
                    return field.boss.Phase==2?"RedcliffStorm":"Redcliff";
            }
            if(game.DarkForest&&game.DarkForest.BossStarted&&!game.DarkForest.BossDefeated)return "Bronn";
            if(game.Castle&&game.Castle.InSecretRoom)return "SecretRoom";
            if(game.Story&&game.Story.EnemyAwake&&game.LivingEnemies>0)return "Marauder";
            return location;
        }

        void ChangeTrack(string desired) {
            track=desired;
            if(desired==null){foreground=-1;return;}

            // A quick return to the last area can reuse the loop that's still fading out.
            for(int i=0;i<music.Length;i++){
                if(music[i].clip&&music[i].clip.name==desired){
                    foreground=i;
                    return;
                }
            }
            int next=foreground==0?1:0;
            if(foreground<0&&musicFade[0]>musicFade[1])next=1;
            var incoming=music[next];
            ReleaseClip(incoming);
            pausedForCombat[next]=false;
            incoming.clip=Resources.Load<AudioClip>("Score/Music/"+desired);
            if(!incoming.clip){foreground=-1;return;}
            musicFade[next]=0;
            incoming.volume=0;
            incoming.Play();
            foreground=next;
        }

        static void ReleaseClip(AudioSource source) {
            var clip=source.clip;
            if(!clip)return;
            source.Stop();
            source.clip=null;
            Resources.UnloadAsset(clip);
        }
    }
}
