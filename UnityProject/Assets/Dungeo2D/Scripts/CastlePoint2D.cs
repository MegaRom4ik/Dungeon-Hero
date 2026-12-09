using UnityEngine;
namespace DungeoHero.TwoD {
    public sealed class CastlePoint2D : MonoBehaviour {
        public enum Kind {Tracks,Order,Cache,Camp,Winch,SecretDoor,ReturnDoor,PuzzleClue,Dial,SecretLetter,EscapeOrder,Exit,Reaction}
        public Kind kind;public string caption;[TextArea]public string text;public bool room;public int slot;public SpriteRenderer signal;
        public bool Read {get;set;}
        public bool Near(HeroPlayer2D h)=>h&&Mathf.Abs(h.transform.position.x-transform.position.x)<1.55f&&Mathf.Abs(h.transform.position.y+.65f-transform.position.y)<1.2f;
    }
}
