using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace DungeoHero.TwoD {
    public static class FinalePreview230 {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Start(){if(Application.isEditor||Array.IndexOf(Environment.GetCommandLineArgs(),"--finale")<0)return;FieldChapter170.RetryAtChoice=true;SceneManager.LoadScene("CastleField2D");}
    }
}
