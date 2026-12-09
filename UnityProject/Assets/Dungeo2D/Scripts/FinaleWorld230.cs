using System.Collections.Generic;
using UnityEngine;
namespace DungeoHero.TwoD {
    // All finale scenery lives outside the field's collision bounds; restarting unloads it normally.
    public sealed partial class FinaleWorld230 : MonoBehaviour {
        public const float Origin=160;
        public const float DragonTouchdown=6f, DragonRoar=7.15f, DragonLandingDuration=9f;
        static readonly AnimationCurve LandingAltitude=new AnimationCurve(
            new Keyframe(0,4.45f,0,-.7f),new Keyframe(2.5f,2.8f,-1.05f,-1.05f),
            new Keyframe(4.85f,1.05f,-.6f,-.6f),new Keyframe(5.7f,.35f,-.9f,-.9f),
            new Keyframe(DragonTouchdown,0,-1.25f,0));
        static readonly AnimationCurve PawTuck=new AnimationCurve(
            new Keyframe(0,.85f),new Keyframe(3.65f,1),new Keyframe(5.7f,0));
        static readonly AnimationCurve LandingDip=new AnimationCurve(
            new Keyframe(DragonTouchdown,0),new Keyframe(6.18f,1),new Keyframe(6.52f,.32f),new Keyframe(7,0));
        static readonly AnimationCurve RoarLift=new AnimationCurve(
            new Keyframe(6.84f,0),new Keyframe(7.47f,1),new Keyframe(7.9f,.8f),new Keyframe(8.65f,0));
        const float DragonWidth=10.5f, DragonContactY=-.14f;
        const float ArenaPanoramaWidth=23f, ArenaPanoramaHeight=15.333f, PaintedGroundEdgeY=1f/6;
        // Throat and claw tips on Dragon230, measured from the lower-left corner of the sprite.
        static readonly Vector2 Throat=new Vector2(.072f,.28f);
        static readonly Vector2[] Paws={
            new Vector2(.156f,.035f), new Vector2(.431f,.016f), new Vector2(.682f,.023f)
        };
        readonly SpriteRenderer[] pawShadows=new SpriteRenderer[Paws.Length];
        public Sprite crater,dragon,dawn,dungeon,forest,forestNear,storm,flat,cellKey,prisonFloor,forestFloor;
        public Sprite[] villagers;
        Transform scenery,actors,forestPath;SpriteRenderer backdrop,stormLayer,forestLayer,skyFire,beast,halo,breathGlow;
        readonly List<SpriteRenderer> people=new List<SpriteRenderer>();
        sealed class Mote {public SpriteRenderer art;public Vector2 velocity;public float life,total,size;public Color color;}
        DragonMotion230 dragonMotion;Mote[] motes;int cursor;Sprite soft;Texture2D texture;float clock,ambient;int scene=-1;
        public float SkyStrength {get;private set;}
        public Vector3 Mouth=>breathGlow.transform.position;
        public Vector3 DragonFoot=>new Vector3(Origin+3.9f,.2f,0);
        static Color Ember=new Color(1,.36f,.055f);
        SpriteRenderer Art(string name,Sprite sprite,Vector2 pos,Vector2 size,int order,Color color,Transform parent=null){var g=new GameObject(name);g.transform.SetParent(parent?parent:scenery,false);g.transform.position=new Vector3(Origin+pos.x,pos.y,0);var sr=g.AddComponent<SpriteRenderer>();sr.sprite=sprite;sr.sortingOrder=order;sr.color=color;if(sprite)g.transform.localScale=new Vector3(size.x/sprite.bounds.size.x,size.y/sprite.bounds.size.y,1);return sr;}
        public void Initialize(){if(scenery)return;scenery=new GameObject("Finale scenery").transform;scenery.SetParent(transform,false);actors=new GameObject("Rescued people — canonical human scale").transform;actors.SetParent(scenery,false);
            texture=new Texture2D(32,32,TextureFormat.RGBA32,false);texture.filterMode=FilterMode.Bilinear;for(int y=0;y<32;y++)for(int x=0;x<32;x++){float r=Vector2.Distance(new Vector2(x,y),Vector2.one*15.5f)/16;texture.SetPixel(x,y,new Color(1,1,1,Mathf.Pow(Mathf.Clamp01(1-r),1.8f)));}texture.Apply();soft=Sprite.Create(texture,new Rect(0,0,32,32),Vector2.one*.5f,32);
            backdrop=Art("Painted finale panorama",crater,new Vector2(0,4),new Vector2(ArenaPanoramaWidth,ArenaPanoramaHeight),-45,Color.white);
            stormLayer=Art("Firestorm panorama crossfade",storm,new Vector2(0,4),new Vector2(ArenaPanoramaWidth,ArenaPanoramaHeight),-44,Color.clear);
            forestLayer=Art("Near forest parallax",forestNear,new Vector2(0,3.2f),new Vector2(25,25*forestNear.bounds.size.y/forestNear.bounds.size.x),-35,Color.clear);
            forestPath=new GameObject("Finale forest path").transform;
            forestPath.SetParent(scenery,false);
            if(forestFloor){
                // The sprite's bottom-left pivot and height match the playable forest ground.
                Vector2 size=forestFloor.bounds.size;
                for(int tile=-2;tile<2;tile++)
                    Art("Forest path turf and soil",forestFloor,new Vector2(tile*size.x,-3.05f),
                        size,0,new Color(.87f,.94f,.83f),forestPath);
            }
            skyFire=Art("Eruption sky veil",soft,new Vector2(2,5),new Vector2(24,13),-40,new Color(1,.12f,.02f,0));
            halo=Art("Eclipse atmospheric bloom",soft,new Vector2(3.5f,4),new Vector2(12,10),-20,new Color(1,.2f,.02f,.22f));
            beast=Art("Ancient obsidian dragon",dragon,new Vector2(3.7f,4),new Vector2(DragonWidth,DragonWidth*dragon.bounds.size.y/dragon.bounds.size.x),4,Color.white);
            dragonMotion=beast.gameObject.AddComponent<DragonMotion230>();dragonMotion.Initialize(beast);
            for(int i=0;i<Paws.Length;i++){
                pawShadows[i]=Art("Dragon paw contact shadow",soft,Vector2.zero,
                    new Vector2(1.76f,.34f),3,Color.clear);
            }
            breathGlow=Art("Molten throat light",soft,new Vector2(-.8f,2.1f),Vector2.one*1.4f,5,new Color(1,.28f,.02f,.5f));
            BuildPrison();
            motes=new Mote[220];for(int i=0;i<motes.Length;i++){var sr=Art("Ember pool "+i,soft,Vector2.zero,Vector2.one,23,Color.clear);sr.enabled=false;motes[i]=new Mote{art=sr};}
            var ground=new GameObject("Crater continuous floor");ground.transform.SetParent(transform,false);ground.layer=LayerMask.NameToLayer("DungeoSolid2D");ground.transform.position=new Vector3(Origin,-.5f,0);ground.AddComponent<BoxCollider2D>().size=new Vector2(28,1);
            foreach(float x in new[]{-7.4f,7.4f}){var bound=new GameObject("Crater boundary");bound.transform.SetParent(transform,false);bound.layer=ground.layer;bound.transform.position=new Vector3(Origin+x,3,0);bound.AddComponent<BoxCollider2D>().size=new Vector2(.3f,12);}
            if(villagers!=null)for(int i=0;i<6;i++){var sprite=villagers[i%villagers.Length];if(!sprite)continue;float h=HumanProportions2D.StandingHeight;var person=Art("Survivor "+i,sprite,new Vector2(i*.65f-1,0),new Vector2(h*sprite.bounds.size.x/sprite.bounds.size.y,h),10,Color.white,actors);people.Add(person);}
            ShowDragon();
        }
        public void ShowDragon(){Initialize();scene=-1;backdrop.sprite=crater;backdrop.transform.position=new Vector3(Origin,4,0);backdrop.transform.localScale=new Vector3(ArenaPanoramaWidth/crater.bounds.size.x,ArenaPanoramaHeight/crater.bounds.size.y,1);backdrop.color=Color.white;beast.enabled=halo.enabled=breathGlow.enabled=true;dragonMotion.SetVisible(true);actors.gameObject.SetActive(false);prison.gameObject.SetActive(false);forestPath.gameObject.SetActive(false);stormLayer.color=forestLayer.color=Color.clear;SkyStrength=0;skyFire.color=Color.clear;PoseDragonLanding(0);}
        public void ShowRescue(int page){
            Initialize();
            scene=page;
            actors.gameObject.SetActive(true);
            beast.enabled=halo.enabled=breathGlow.enabled=false;
            dragonMotion.SetVisible(false);
            foreach(var shadow in pawShadows)shadow.enabled=false;
            prison.gameObject.SetActive(page==0);
            forestPath.gameObject.SetActive(page==1);
            stormLayer.color=Color.clear;
            forestLayer.color=page==1?Color.white:Color.clear;
            ClearAttack();
            Sprite sprite=page==0?dungeon:page==1?forest:dawn;
            float width=page==1?29:25;
            float height=width*sprite.bounds.size.y/sprite.bounds.size.x;
            backdrop.sprite=sprite;
            backdrop.transform.localScale=new Vector3(width/sprite.bounds.size.x,height/sprite.bounds.size.y,1);
            backdrop.transform.position=new Vector3(Origin,page==0?2.15f:page==1?3.2f:4,0);
            backdrop.color=page==0?new Color(.65f,.72f,.8f):page==1?new Color(.72f,.85f,.88f):Color.white;
            skyFire.color=Color.clear;
            PoseRescue(0);
        }
        public void PoseRescue(float time){
            if(scene==0){PosePrison(time,true);return;}
            for(int i=0;i<people.Count;i++){
                var person=people[i];
                bool walking=scene==1;
                float x=walking?2.0f-i*.80f+time*.53f:1.25f+i*.77f;
                person.transform.position=new Vector3(Origin+x,walking?0:.02f,0);
                person.transform.rotation=Quaternion.Euler(0,0,walking?Mathf.Sin(time*7+i*1.8f)*2:0);
                person.flipX=walking;
                person.sortingOrder=10;
                person.color=Color.white;
            }
        }
        Vector3 DragonPoint(Vector2 normalized){
            var bounds=dragon.bounds;
            return bounds.min+new Vector3(bounds.size.x*normalized.x,bounds.size.y*normalized.y,0);
        }
        public void PoseDragonLanding(float time){
            float height=Mathf.Max(0,LandingAltitude.Evaluate(time));
            float approach=Mathf.Clamp01(time/DragonTouchdown);
            float braking=Mathf.SmoothStep(1,0,Mathf.InverseLerp(5.5f,7.05f,time));
            float wingStroke=Mathf.Sin(time*4.7f+.9f)*braking;
            float drift=Mathf.SmoothStep(2.8f,0,approach);
            float pitch=Mathf.SmoothStep(3.5f,-5,Mathf.Clamp01(time/3.4f))
                +Mathf.SmoothStep(0,5,Mathf.InverseLerp(3.7f,DragonTouchdown,time));
            dragonMotion.Pose(time,wingStroke,PawTuck.Evaluate(time),LandingDip.Evaluate(time),RoarLift.Evaluate(time));
            PlaceDragon(time,height,drift,pitch,0);
        }

        public void PoseDragon(float time,float descent,float rage){
            if(!beast)return;
            dragonMotion.Pose(time);
            float airborne=1-Mathf.Clamp01(descent);
            PlaceDragon(time,airborne*(6+Mathf.Sin(time*1.7f)*.09f),0,Mathf.Sin(time*.8f)*.65f*airborne,rage);
        }

        void PlaceDragon(float time,float height,float drift,float pitch,float rage){
            float scale=DragonWidth/dragon.bounds.size.x;
            float plantedPawY=DragonPoint(Paws[1]).y;
            float groundedY=DragonContactY-plantedPawY*scale;
            beast.transform.localScale=new Vector3(scale,scale,1);
            beast.transform.rotation=Quaternion.Euler(0,0,pitch);
            beast.transform.position=new Vector3(Origin+3.7f+drift,groundedY+height,0);
            float contactOpacity=.88f*Mathf.SmoothStep(0,1,1-height);
            for(int i=0;i<pawShadows.Length;i++){
                var shadow=pawShadows[i];
                var paw=DragonPoint(Paws[i]);
                shadow.transform.position=new Vector3(dragonMotion.Point(paw).x,
                    DragonContactY+(paw.y-plantedPawY)*scale-.018f,0);
                shadow.enabled=beast.enabled;
                shadow.color=new Color(0,0,0,contactOpacity);
            }
            breathGlow.transform.position=dragonMotion.Point(DragonPoint(Throat));
            breathGlow.color=new Color(1,.24f,.025f,.3f+rage*.5f+Mathf.Sin(time*7)*.08f);
            halo.color=new Color(1,.15f,.025f,.18f+rage*.18f);
        }

        public void FrameDragonArena(Camera camera){
            if(scene!=-1)return;
            Vector3 view=camera.transform.position;
            float halfHeight=camera.orthographicSize+.06f;
            float width=Mathf.Max(ArenaPanoramaWidth,2*(halfHeight*camera.aspect+Mathf.Abs(view.x-Origin)));
            // Keep the painted platform aligned with the arena while the shot opens up.
            float top=view.y+halfHeight-PaintedGroundEdgeY;
            float bottom=PaintedGroundEdgeY-(view.y-halfHeight);
            float height=Mathf.Max(ArenaPanoramaHeight,Mathf.Max(top/.75f,bottom/.25f));
            Vector3 center=new Vector3(Origin,PaintedGroundEdgeY+height*.25f,0);
            backdrop.transform.position=stormLayer.transform.position=center;
            backdrop.transform.localScale=new Vector3(width/crater.bounds.size.x,height/crater.bounds.size.y,1);
            stormLayer.transform.localScale=new Vector3(width/storm.bounds.size.x,height/storm.bounds.size.y,1);
        }

        public void DragonLandingImpact(){
            foreach(var shadow in pawShadows){
                Vector3 contact=shadow.transform.position;
                Emit(contact,18,new Color(.46f,.31f,.24f,.64f),1.1f,2.7f);
                Emit(contact,12,Ember,2.3f);
            }
        }
        public void SetSky(float strength){SkyStrength=Mathf.Clamp01(strength);stormLayer.color=new Color(1,1,1,SkyStrength);backdrop.color=Color.Lerp(Color.white,new Color(.75f,.55f,.7f),SkyStrength);skyFire.color=new Color(1,.16f,.015f,SkyStrength*.65f);}
        public void Emit(Vector3 pos,int count,Color color,float speed=3,float scale=1){Initialize();for(int i=0;i<count;i++){var p=motes[cursor++%motes.Length];p.life=p.total=.4f+(i%7)*.12f;p.color=color;p.size=(.035f+(i%5)*.035f)*scale;p.art.enabled=true;p.art.transform.position=pos;p.velocity=new Vector2(Mathf.Cos(i*2.399f+clock)*speed,Mathf.Sin(i*2.399f+clock)*speed+1);}}
        public void Burst(float x){Emit(new Vector3(Origin+x,.2f,0),45,Ember,4);}
        public void Advance(float dt){Initialize();clock+=dt;ambient+=dt;if(ambient>.08f){ambient=0;Emit(new Vector3(Origin+Mathf.Sin(clock*7.7f)*10,scene>=0?5:.1f,0),2,scene>=0?new Color(1,.85f,.45f,.45f):Ember,.4f);}foreach(var p in motes)if(p.life>0){p.life-=dt;if(p.life<=0){p.art.enabled=false;continue;}p.art.transform.position+=(Vector3)p.velocity*dt;p.velocity+=new Vector2(.2f,scene<0?.2f:-.3f)*dt;p.art.transform.localScale=new Vector3(p.size,p.size*(scene<0?2:1),1);p.art.color=new Color(p.color.r,p.color.g,p.color.b,p.color.a*Mathf.Clamp01(p.life/p.total));}}
        void OnDestroy(){if(attackMaterial)Destroy(attackMaterial);if(soft)Destroy(soft);if(texture)Destroy(texture);}
    }
}
