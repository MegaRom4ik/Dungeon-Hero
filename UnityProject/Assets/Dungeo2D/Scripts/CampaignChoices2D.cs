using System;
using UnityEngine;
namespace DungeoHero.TwoD {
    public static class CampaignChoices2D {
        public enum KyleFate {Unresolved,Spared,Killed}
        public static KyleFate Kyle {get;private set;}
        public static bool KyleHelped {get;private set;}
        public static bool FerrymanHelped {get;private set;}
        public static void ResetFerryman(){FerrymanHelped=false;}
        public static void HelpFerryman(){FerrymanHelped=true;}
        public static bool BronnWeaknessKnown=>Kyle==KyleFate.Spared;
        public static bool BronnDefeated {get;private set;}
        public static bool HasCastleKey {get;private set;}
        public static bool LordLetterRead {get;private set;}
        public static bool CastleSecretFound {get;private set;}
        public static bool LordFledCastle {get;private set;}
        public static bool CastleCompleted {get;private set;}
        public static bool ThroneCompleted {get;private set;}
        public static bool DungeonReached {get;private set;}
        public static bool DungeonCompleted {get;private set;}
        public static bool RedcliffDefeated {get;private set;}
        public static bool HasCellKey {get;private set;}
        public static bool FieldCompleted {get;private set;}
        public enum FinalDecision {None,Rescue,Dragon}
        public static FinalDecision FinalChoice {get;private set;}
        public static bool PeopleRescued {get;private set;}
        public static bool DragonEnding {get;private set;}
        public static bool ChooseFinale(bool rescue){if(!HasCellKey||FinalChoice!=FinalDecision.None)return false;CompleteField();FinalChoice=rescue?FinalDecision.Rescue:FinalDecision.Dragon;if(!rescue)HasCellKey=false;return true;}
        public static void FinishFinale(bool rescue){if(rescue&&FinalChoice==FinalDecision.Rescue)PeopleRescued=true;if(!rescue&&FinalChoice==FinalDecision.Dragon)DragonEnding=true;}
        public static void ResetField(){FinalChoice=FinalDecision.None;PeopleRescued=DragonEnding=false;RedcliffDefeated=false;HasCellKey=false;FieldCompleted=false;}
        public static void DefeatRedcliff(){RedcliffDefeated=true;}
        public static void TakeCellKey(){if(RedcliffDefeated)HasCellKey=true;}
        public static void CompleteField(){if(HasCellKey)FieldCompleted=true;}
        public static void ResetDungeon(){ResetField();DungeonCompleted=false;}
        public static void CompleteDungeon(){DungeonCompleted=true;}
        public static void ResetThrone(){ResetDungeon();ThroneCompleted=false;LordFledCastle=false;DungeonReached=false;}
        public static void CompleteThrone(){ThroneCompleted=true;LordFledCastle=true;DungeonReached=true;}
        public static void ResetCastle(){CastleSecretFound=false;CastleCompleted=false;ResetThrone();}
        public static void DiscoverCastleSecret(){CastleSecretFound=true;}
        public static void CompleteCastle(){CastleCompleted=true;}
        public static void ResetBronn(){BronnDefeated=false;HasCastleKey=false;LordLetterRead=false;}
        public static void DefeatBronn(){BronnDefeated=true;}
        public static void TakeCastleKey(){if(BronnDefeated)HasCastleKey=true;}
        public static void ReadLordLetter(){if(BronnDefeated)LordLetterRead=true;}
        public static void ResetKyle(){Kyle=KyleFate.Unresolved;KyleHelped=false;}
        public static bool DecideKyle(bool spare,bool helped){if(Kyle!=KyleFate.Unresolved)return false;Kyle=spare?KyleFate.Spared:KyleFate.Killed;KyleHelped=spare && helped;return true;}
        public static void ResetCampaign(){HeroJournal290.ResetJourney();ResetFerryman();ResetKyle();ResetBronn();ResetCastle();}
        [Serializable]
        internal sealed class Progress {
            public KyleFate Kyle;
            public bool KyleHelped;
            public bool FerrymanHelped;
            public bool BronnDefeated;
            public bool HasCastleKey;
            public bool LordLetterRead;
            public bool CastleSecretFound;
            public bool LordFledCastle;
            public bool CastleCompleted;
            public bool ThroneCompleted;
            public bool DungeonReached;
            public bool DungeonCompleted;
            public bool RedcliffDefeated;
            public bool HasCellKey;
            public bool FieldCompleted;
        }

        internal static Progress CaptureProgress() => new Progress {
            Kyle = Kyle,
            KyleHelped = KyleHelped,
            FerrymanHelped = FerrymanHelped,
            BronnDefeated = BronnDefeated,
            HasCastleKey = HasCastleKey,
            LordLetterRead = LordLetterRead,
            CastleSecretFound = CastleSecretFound,
            LordFledCastle = LordFledCastle,
            CastleCompleted = CastleCompleted,
            ThroneCompleted = ThroneCompleted,
            DungeonReached = DungeonReached,
            DungeonCompleted = DungeonCompleted,
            RedcliffDefeated = RedcliffDefeated,
            HasCellKey = HasCellKey,
            FieldCompleted = FieldCompleted,
        };

        internal static void RestoreProgress(Progress progress) {
            ResetCampaign();
            Kyle = progress.Kyle;
            KyleHelped = progress.KyleHelped;
            FerrymanHelped = progress.FerrymanHelped;
            BronnDefeated = progress.BronnDefeated;
            HasCastleKey = progress.HasCastleKey;
            LordLetterRead = progress.LordLetterRead;
            CastleSecretFound = progress.CastleSecretFound;
            LordFledCastle = progress.LordFledCastle;
            CastleCompleted = progress.CastleCompleted;
            ThroneCompleted = progress.ThroneCompleted;
            DungeonReached = progress.DungeonReached;
            DungeonCompleted = progress.DungeonCompleted;
            RedcliffDefeated = progress.RedcliffDefeated;
            HasCellKey = progress.HasCellKey;
            FieldCompleted = progress.FieldCompleted;
        }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]static void ResetSession(){ResetCampaign();}
    }
}
