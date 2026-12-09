using UnityEngine;
namespace DungeoHero.TwoD {
    public static class ActorPhysics2D {
        static PhysicsMaterial2D surface;
        public static void Apply(Collider2D collider) {
            if(!surface)surface=new PhysicsMaterial2D("Actor — no wall friction") {
                hideFlags=HideFlags.HideAndDontSave,friction=0,bounciness=0,
                frictionCombine=PhysicsMaterialCombine2D.Minimum,
                bounceCombine=PhysicsMaterialCombine2D.Minimum
            };
            collider.sharedMaterial=surface;
        }
        public static bool IsGrounded(BoxCollider2D shape,LayerMask mask,ContactPoint2D[] contacts,RaycastHit2D[] probes) {
            if(!shape || !shape.enabled || !shape.attachedRigidbody || !shape.attachedRigidbody.simulated)return false;
            var filter=new ContactFilter2D();filter.SetLayerMask(mask);filter.useTriggers=false;
            int count=shape.GetContacts(filter,contacts);
            for(int i=0;i<count;i++)if(contacts[i].normal.y>=.65f)return true;
            var bounds=shape.bounds;
            var foot=new Vector2(bounds.center.x,bounds.min.y+.035f);
            count=Physics2D.BoxCast(foot,new Vector2(bounds.size.x*.8f,.04f),0,Vector2.down,filter,probes,.11f);
            // An initial overlap reports an artificial upward normal, even beside a wall.
            // Actual support at zero distance is handled by contact normals above.
            for(int i=0;i<count;i++)if(probes[i].distance>.001f && probes[i].normal.y>=.65f)return true;
            return false;
        }
    }
}
