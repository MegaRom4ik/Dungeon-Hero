Shader "Dungeo Hero/Watchtower Panorama" {
 Properties {
  [PerRendererData] _MainTex ("Original panorama",2D)="white"{}
  _EditedTex ("Locally edited panorama",2D)="white"{}
  _PatchBounds ("Left fade start/end, right fade start/end",Vector)=(.045,.065,.305,.325)
  _TopFade ("Upper fade start/end",Vector)=(.78,.87,0,0)
 }
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "CanUseSpriteAtlas"="False"}
  Cull Off Lighting Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass { CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex,_EditedTex;float4 _PatchBounds,_TopFade;
   struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
   struct v2f {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
   v2f vert(appdata v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color;return o;}
   fixed4 frag(v2f i):SV_Target{
    fixed4 original=tex2D(_MainTex,i.uv),edited=tex2D(_EditedTex,i.uv);
    float mask=smoothstep(_PatchBounds.x,_PatchBounds.y,i.uv.x)*(1-smoothstep(_PatchBounds.z,_PatchBounds.w,i.uv.x))*(1-smoothstep(_TopFade.x,_TopFade.y,i.uv.y));
    return lerp(original,edited,mask)*i.color;
   }
   ENDCG
  }
 }
}
