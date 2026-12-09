Shader "Dungeo Hero/Runic Grille Clip" {
 Properties { [PerRendererData] _MainTex("Grille",2D)="white"{} _Color("Tint",Color)=(1,1,1,1) _ClipTop("Lintel height",Float)=3.29 _ClipBottom("Threshold height",Float)=-0.04 }
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True"}
  Cull Off Lighting Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;fixed4 _Color;float _ClipTop,_ClipBottom;
   struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
   struct v2f {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;float height:TEXCOORD1;};
   v2f vert(appdata v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color*_Color;o.height=mul(unity_ObjectToWorld,v.vertex).y;return o;}
   fixed4 frag(v2f i):SV_Target {clip(_ClipTop-i.height);clip(i.height-_ClipBottom);return tex2D(_MainTex,i.uv)*i.color;}
   ENDCG
  }
 }
}
