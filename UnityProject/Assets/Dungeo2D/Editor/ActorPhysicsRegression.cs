using System;
using DungeoHero.TwoD;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class ActorPhysicsRegression {
    public static void Run() {
        if(!Application.isBatchMode)throw new Exception("Run in a separate batch project.");
        var mode=Physics2D.simulationMode;var gravity=Physics2D.gravity;
        try {
            Physics2D.simulationMode=SimulationMode2D.Script;Physics2D.gravity=new Vector2(0,-9.81f);
            float before=Scenario(false,1,false);
            if(before<1.5f)throw new Exception("Original friction sticking was not reproduced: "+before);
            Scenario(true,1,true);Scenario(true,-1,true);
            foreach(float height in new[]{.4f,.9f,1.3f}){ObstacleScenario(height,1);ObstacleScenario(height,-1);}
            Debug.Log("DUNGEO_WALL_JUMP_REGRESSION_PASSED original_stuck_y="+before+" fixed_left_and_right_landed=true");
        }finally {Physics2D.simulationMode=mode;Physics2D.gravity=gravity;}
    }
    static void ObstacleScenario(float height,int direction) {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var floor=new GameObject("Floor").AddComponent<BoxCollider2D>();floor.transform.position=new Vector3(0,-.5f,0);floor.size=new Vector2(100,1);
        var wall=new GameObject("Jump obstacle").AddComponent<BoxCollider2D>();wall.transform.position=new Vector3(direction*.75f,height/2,0);wall.size=new Vector2(1,height);
        var hero=new GameObject("Hero at obstacle");var body=hero.AddComponent<Rigidbody2D>();body.gravityScale=2.5f;body.freezeRotation=true;
        var shape=hero.AddComponent<BoxCollider2D>();shape.size=new Vector2(.5f,1.4f);ActorPhysics2D.Apply(shape);
        body.position=new Vector2(0,.71f);body.linearVelocity=new Vector2(direction*5.3f,8.7f);Physics2D.SyncTransforms();
        for(int i=0;i<120;i++){body.linearVelocity=new Vector2(direction*5.3f,body.linearVelocity.y);Physics2D.Simulate(.02f);}
        if(body.position.x*direction<3 || Mathf.Abs(body.position.y-.7f)>.08f)throw new Exception("Obstacle jump failed height="+height+" direction="+direction+" position="+body.position);
    }
    static float Scenario(bool fix,int direction,bool checkGround) {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var floor=new GameObject("Floor").AddComponent<BoxCollider2D>();floor.transform.position=new Vector3(0,-.5f,0);floor.size=new Vector2(10,1);
        var wall=new GameObject("Obstacle side").AddComponent<BoxCollider2D>();wall.transform.position=new Vector3(direction*.75f,3,0);wall.size=new Vector2(1,6);
        var rough=new PhysicsMaterial2D("Rough obstacle"){friction=.8f};wall.sharedMaterial=rough;
        var hero=new GameObject("Hero physics reproduction");var body=hero.AddComponent<Rigidbody2D>();body.gravityScale=2.5f;body.freezeRotation=true;
        var shape=hero.AddComponent<BoxCollider2D>();shape.size=new Vector2(.5f,1.4f);body.position=new Vector2(0,2);body.linearVelocity=new Vector2(direction*5.3f,8.7f);
        if(fix)ActorPhysics2D.Apply(shape);
        Physics2D.SyncTransforms();
        var contacts=new ContactPoint2D[16];var probes=new RaycastHit2D[8];bool fell=false;
        for(int i=0;i<180;i++){
            body.linearVelocity=new Vector2(direction*5.3f,body.linearVelocity.y);Physics2D.Simulate(.02f);
            if(i==12 && checkGround && ActorPhysics2D.IsGrounded(shape,1,contacts,probes))throw new Exception("Side wall incorrectly counted as ground.");
            if(body.linearVelocity.y< -1)fell=true;
        }
        float y=body.position.y;
        if(checkGround && (!fell||Mathf.Abs(y-.7f)>.08f||!ActorPhysics2D.IsGrounded(shape,1,contacts,probes)))throw new Exception("Wall slide/landing failed direction="+direction+" y="+y+" fell="+fell);
        UnityEngine.Object.DestroyImmediate(rough);return y;
    }
}
