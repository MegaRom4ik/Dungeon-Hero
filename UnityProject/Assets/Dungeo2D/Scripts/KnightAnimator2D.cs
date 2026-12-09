using UnityEngine;
namespace DungeoHero.TwoD {
    [RequireComponent(typeof(Animator),typeof(SpriteRenderer))]
    public sealed class KnightAnimator2D : MonoBehaviour {
        public bool bandit;
        Animator anim;
        SpriteRenderer sprite;
        Color tint;
        float flashUntil;
        bool dead;
        int combo;
        float lastAttack;
        public void Initialize() {anim=GetComponent<Animator>();sprite=GetComponent<SpriteRenderer>();tint=sprite.color;if(!bandit){anim.SetBool("noBlood",true);anim.SetBool("WallSlide",false);anim.SetBool("IdleBlock",false);}}
        public void Motion(float horizontal,float vertical,bool grounded,int facing) {
            if(!anim || dead)return;
            sprite.flipX=bandit?facing>0:facing<0;
            anim.SetInteger("AnimState",Mathf.Abs(horizontal)>0.1f?(bandit?2:1):(bandit?1:0));
            anim.SetFloat(bandit?"AirSpeed":"AirSpeedY",vertical);anim.SetBool("Grounded",grounded);
            sprite.color=Time.time<flashUntil?Color.white:tint;
        }
        public void ResetHeroPose(int facing) {
            if(!anim||bandit||dead)return;
            anim.ResetTrigger("Jump");
            anim.ResetTrigger("Attack1");
            anim.ResetTrigger("Attack2");
            anim.ResetTrigger("Attack3");
            anim.ResetTrigger("Hurt");
            // A checkpoint return skips the falling state that normally exits Jump.
            Motion(0,0,true,facing);
            anim.Play("Base Layer.Idle",0,0);
            anim.Update(0);
        }
        public void Jump() {if(!dead)anim.SetTrigger("Jump");}
        public void Attack() {
            if(dead)return;
            combo=Time.time-lastAttack>1.1f?1:combo%3+1;lastAttack=Time.time;
            anim.SetTrigger(bandit?"Attack":"Attack"+combo);
        }
        public void Hurt(bool interrupt=true) {if(!dead){flashUntil=Time.time+0.12f;if(interrupt)anim.SetTrigger("Hurt");}}
        public void Die() {if(dead)return;dead=true;sprite.color=tint;anim.SetTrigger("Death");}
        // The vendor controller contains an optional wall-slide event; this scene does not enable it.
        public void AE_SlideDust() {}
    }
}
