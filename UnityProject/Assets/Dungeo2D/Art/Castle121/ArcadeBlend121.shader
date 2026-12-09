Shader "Dungeo Hero/Arcade Depth Blend" {
 Properties {[PerRendererData] _MainTex("Arcade",2D)="white"{} _SpriteRect("Atlas rect",Vector)=(0,0,1,1)}
 SubShader {Tags {"Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="False"} Cull Off Lighting Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
 Pass {CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex;float4 _SpriteRect;
 struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
 struct v2f {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
 v2f vert(appdata v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color;return o;}
 fixed4 frag(v2f i):SV_Target {fixed4 c=tex2D(_MainTex,i.uv)*i.color;float y=(i.uv.y-_SpriteRect.y)/_SpriteRect.w;c.a*=1-smoothstep(.88,1,y);return c;}
 ENDCG}
 }
}
