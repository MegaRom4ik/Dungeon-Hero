using UnityEngine;
namespace DungeoHero.TwoD {
    // Animate the painted dragon with a single continuous mesh.
    public sealed class DragonMotion230 : MonoBehaviour {
        Mesh mesh;Material material;MeshRenderer visible;Vector3[] basis,vertices;SpriteRenderer source;
        Bounds bounds;
        float phase, stroke, reach, dip, lift;

        public void Initialize(SpriteRenderer sprite){source=sprite;const int cols=40,rows=28;basis=new Vector3[(cols+1)*(rows+1)];vertices=new Vector3[basis.Length];var uv=new Vector2[basis.Length];var triangles=new int[cols*rows*6];var b=bounds=sprite.sprite.bounds;var r=sprite.sprite.textureRect;var tex=sprite.sprite.texture;for(int y=0;y<=rows;y++)for(int x=0;x<=cols;x++){int i=y*(cols+1)+x;float u=x/(float)cols,v=y/(float)rows;basis[i]=new Vector3(b.min.x+b.size.x*u,b.min.y+b.size.y*v,0);uv[i]=new Vector2((r.x+r.width*u)/tex.width,(r.y+r.height*v)/tex.height);}int t=0;for(int y=0;y<rows;y++)for(int x=0;x<cols;x++){int a=y*(cols+1)+x;triangles[t++]=a;triangles[t++]=a+cols+1;triangles[t++]=a+1;triangles[t++]=a+1;triangles[t++]=a+cols+1;triangles[t++]=a+cols+2;}mesh=new Mesh{name="Animated dragon wing lattice"};mesh.vertices=basis;mesh.uv=uv;mesh.triangles=triangles;mesh.RecalculateBounds();var child=new GameObject("Living wing membranes");child.transform.SetParent(transform,false);child.AddComponent<MeshFilter>().sharedMesh=mesh;visible=child.AddComponent<MeshRenderer>();material=new Material(Shader.Find("Sprites/Default"));material.mainTexture=tex;visible.sharedMaterial=material;visible.sortingOrder=sprite.sortingOrder;source.forceRenderingOff=true;}
        public void Pose(float time,float wingStroke=0,float pawTuck=0,float bodyDip=0,float headLift=0){
            if(!mesh)return;
            phase=time*1.5f;
            stroke=wingStroke;
            reach=pawTuck;
            dip=bodyDip;
            lift=headLift;
            for(int i=0;i<basis.Length;i++)vertices[i]=Deform(basis[i]);
            mesh.vertices=vertices;
            mesh.RecalculateBounds();
            visible.enabled=source.enabled;
        }

        public Vector3 Point(Vector3 localPoint)=>transform.TransformPoint(Deform(localPoint));

        Vector3 Deform(Vector3 v){
            float x=(v.x-bounds.min.x)/bounds.size.x;
            float y=(v.y-bounds.min.y)/bounds.size.y;
            float wing=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.44f,.94f,y));
            float tip=Mathf.SmoothStep(0,1,Mathf.Abs(x-.49f)*2);
            float foot=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.045f,.31f,y));
            float body=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.045f,.52f,y));
            float head=(1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.14f,.39f,x)))
                *Mathf.SmoothStep(0,1,Mathf.InverseLerp(.09f,.24f,y))*(1-wing);
            v.y+=bounds.size.y*(Mathf.Sin(phase+v.x*.23f)*wing*.0275f
                +stroke*wing*(.09f+.12f*tip)+reach*foot*.105f-dip*body*.075f+lift*head*.095f);
            v.x+=Mathf.Sin(phase+.5f)*wing*v.x*.025f
                +bounds.size.x*((x-.49f)*wing*stroke*-.16f+reach*foot*.065f-lift*head*.018f);
            return v;
        }
        public void SetVisible(bool on){if(visible)visible.enabled=on;}
        void OnDestroy(){if(mesh)Destroy(mesh);if(material)Destroy(material);}
    }
}
