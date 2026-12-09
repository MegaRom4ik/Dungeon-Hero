using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DungeoHero.TwoD {
    internal static class CampaignSave2D {
        const string Key = "DH.Campaign.Checkpoint";
        const int Version = 1;
        const string FirstScene = "AshVillage2D";
        const string FieldScene = "CastleField2D";
        static readonly string[] Scenes = {
            FirstScene, "ForestRoad2D", "LightForest2D", "SwampMarsh2D", "DarkForest2D",
            "CastleCourtyard2D", "ThroneHall2D", "DungeonDepths2D", FieldScene
        };

        [Serializable]
        sealed class Checkpoint {
            public int version;
            public string scene;
            public int health;
            public int potions;
            public GameDifficulty240 difficulty;
            public bool finalChoice;
            public CampaignChoices2D.Progress story;
            public HeroJournal290.SavedEntry[] journal;
        }

        static Checkpoint checkpoint;
        static bool loaded, active, startingNew;
        static bool resumingFinalChoice;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetSession() {
            checkpoint = null;
            loaded = active = startingNew = resumingFinalChoice = false;
        }

        static Checkpoint Current {
            get {
                if (loaded) return checkpoint;
                loaded = true;
                var json = PlayerPrefs.GetString(Key, "");
                if (string.IsNullOrEmpty(json)) return null;

                Checkpoint data;
                try {
                    data = JsonUtility.FromJson<Checkpoint>(json);
                } catch (ArgumentException) {
                    return null;
                }
                if (data == null || data.version != Version || Array.IndexOf(Scenes, data.scene) < 0 ||
                    !Application.CanStreamedLevelBeLoaded(data.scene) || data.health < 1 ||
                    data.potions < 0 || data.potions > 8 || (int)data.difficulty < 0 ||
                    (int)data.difficulty > 2 || data.story == null ||
                    (data.finalChoice && data.scene != FieldScene)) return null;
                return checkpoint = data;
            }
        }

        internal static string ChapterTitle {
            get {
                var data = Current;
                if (data == null) return null;
                int chapter = data.finalChoice ? 9 : Array.IndexOf(Scenes, data.scene);
                return HeroJournal290.Titles[chapter];
            }
        }

        internal static void StartNew(bool saveProgress) {
            CampaignChoices2D.ResetCampaign();
            FieldChapter170.RetryAtArena = FieldChapter170.RetryAtChoice = false;
            resumingFinalChoice = false;
            active = startingNew = saveProgress;
            Time.timeScale = 1;
            SceneManager.LoadScene(FirstScene);
        }

        internal static bool Continue(GamePreferences240 preferences) {
            var data = Current;
            if (data == null) return false;

            CampaignChoices2D.RestoreProgress(data.story);
            HeroJournal290.RestoreEntries(data.journal);
            preferences.Difficulty = data.difficulty;
            preferences.Save();
            FieldChapter170.RetryAtArena = FieldChapter170.RetryAtChoice = false;
            resumingFinalChoice = data.finalChoice;
            active = true;
            startingNew = false;
            Dungeo2DGame.LoadWithPotions(data.scene, data.potions, health: data.health);
            return true;
        }

        internal static void SaveNewGame(Dungeo2DGame game) {
            if (!startingNew || game.gameObject.scene.name != FirstScene) return;
            startingNew = false;
            Save(game, FirstScene, finalChoice: false, newChapter: false);
        }

        internal static void SaveNextChapter(Dungeo2DGame game, string scene) {
            Save(game, scene, finalChoice: false, newChapter: true);
        }

        internal static void SaveFinalChoice(Dungeo2DGame game) {
            Save(game, FieldScene, finalChoice: true, newChapter: false);
        }

        internal static bool ConsumeFinalChoice() {
            bool resume = resumingFinalChoice;
            resumingFinalChoice = false;
            return resume;
        }

        static void Save(Dungeo2DGame game, string scene, bool finalChoice, bool newChapter) {
            if (!active || game.TestInput || game.PreviewInput) return;
            var stats = game.Hero.Data.Stats;
            if (stats.Health <= 0) return;
            var data = new Checkpoint {
                version = Version,
                scene = scene,
                health = newChapter ? stats.MaxHealth : stats.Health,
                potions = stats.Potions,
                difficulty = GameMenu240.Difficulty,
                finalChoice = finalChoice,
                story = CampaignChoices2D.CaptureProgress(),
                journal = HeroJournal290.SaveEntries()
            };
            try {
                PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
                PlayerPrefs.Save();
            } catch (PlayerPrefsException exception) {
                Debug.LogWarning("Unable to save campaign checkpoint: " + exception.Message);
                return;
            }
            checkpoint = data;
            loaded = true;
        }

        internal static void Finish() {
            if (!active) return;
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
            checkpoint = null;
            loaded = true;
            active = false;
        }

        internal static void LeaveGame() {
            active = startingNew = resumingFinalChoice = false;
        }
    }
}
