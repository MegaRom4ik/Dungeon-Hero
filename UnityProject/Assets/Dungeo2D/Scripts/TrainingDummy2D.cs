using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class TrainingDummy2D : MonoBehaviour {
        public int Hits {get;private set;}
        Vector3 origin;TextMesh feedback;
        float until;
        void Awake(){
            origin=transform.position;
            var go=new GameObject("Training hit feedback");go.transform.SetParent(transform,false);go.transform.localPosition=Vector3.up*2.1f;
            feedback=go.AddComponent<TextMesh>();feedback.font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            feedback.fontSize=40;feedback.characterSize=0.06f;feedback.anchor=TextAnchor.MiddleCenter;feedback.color=new Color(1,0.83f,0.40f);
            go.GetComponent<MeshRenderer>().sharedMaterial=feedback.font.material;go.GetComponent<MeshRenderer>().sortingOrder=30;go.SetActive(false);
        }
        public void Hit(){++Hits;if(feedback){feedback.text="+"+Dungeo2DGame.Instance.Hero.Data.Stats.Damage;feedback.gameObject.SetActive(true);}until=Time.time+0.25f;Dungeo2DGame.Instance.Notify("Хороший удар! Попаданий по манекену: "+Hits);}
        void Update(){if(feedback && Time.time>=until)feedback.gameObject.SetActive(false);transform.position=origin+(Time.time<until?Vector3.right*Mathf.Sin((until-Time.time)*60)*0.055f:Vector3.zero);}
    }
}
