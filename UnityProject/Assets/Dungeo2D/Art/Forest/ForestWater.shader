Shader "Dungeo Hero/Forest Stream" {
 Properties {
  _MainTex ("Sprite",2D)="white"{}
  _WaterSize ("Width and depth",Vector)=(5,3.5,0,0)
  _Marsh ("Marsh water",Range(0,1))=0
  _FlowSpeed ("Current speed",Float)=1
  _PreviewTime ("Preview time (-1 uses clock)",Float)=-1
 }
 SubShader {
  Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
  Cull Off Lighting Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
  Pass { CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   float4 _WaterSize; float _Marsh,_FlowSpeed,_PreviewTime;
   struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
   struct v2f {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;float2 world:TEXCOORD1;};
   v2f vert(appdata v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.world=mul(unity_ObjectToWorld,v.vertex).xy;return o;}
   float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
   float noise(float2 p){float2 a=floor(p),b=frac(p);b=b*b*(3-2*b);return lerp(lerp(hash(a),hash(a+float2(1,0)),b.x),lerp(hash(a+float2(0,1)),hash(a+1),b.x),b.y);}
   float fbm(float2 p){float n=0,weight=.5;[unroll]for(int k=0;k<3;k++){n+=noise(p)*weight;p=p*2.03+17.7;weight*=.5;}return n;}
   float streak(float2 p,float time,float density){
    p=float2(p.x*1.7-time,p.y*21);float2 cell=floor(p);float seed=hash(cell);
    float2 f=frac(p);float y=.22+seed*.48;
    return step(density,seed)*smoothstep(.11,0,abs(f.y-y))*smoothstep(0,.13,f.x)*smoothstep(1,.55,f.x);
   }
   fixed4 frag(v2f i):SV_Target {
    float time=(_PreviewTime<0?_Time.y:_PreviewTime)*_FlowSpeed;
    float2 world=floor(i.world*72)/72;
    float width=max(.1,_WaterSize.x),height=max(.1,_WaterSize.y);
    float x=world.x,depth=(1-i.uv.y)*height;
    float wave=.015+.009*sin(x*5-time*1.6)+.006*sin(x*11+time*.7);
    float below=max(0,depth-wave);
    float d=saturate(below/max(.25,height));
    float3 shallow=lerp(float3(.16,.35,.32),float3(.20,.27,.14),_Marsh);
    float3 deep=lerp(float3(.025,.085,.115),float3(.035,.075,.055),_Marsh);
    float3 color=lerp(shallow,deep,smoothstep(0,.95,d));
    // Long uneven reflections are distorted by the current, rather than a tiled dot pattern.
    float reflect=fbm(float2(x*2+sin(depth*30-time)*.14,depth*1.8+time*.08));
    float canopy=smoothstep(.32,.65,reflect);
    color=lerp(color,color*float3(.50,.72,.65),canopy*(1-smoothstep(.15,1.25,depth))*.75);
    float skylight=noise(float2(x*4+sin(depth*60+time)*.17,depth*29-time*.15));
    color+=float3(.10,.19,.16)*smoothstep(.49,.77,skylight)*exp(-depth*1.7);
    // Submerged stones: irregular cells and shaded edges visible through the deeper water.
    float2 rockUV=float2(x*3.1+noise(world*2)*.25,world.y*4.2);
    float2 cell=floor(rockUV),f=frac(rockUV)-.5;float seed=hash(cell);
    float stone=1-smoothstep(.22,.46,length(f*float2(1.05,1.35)));
    float3 rock=lerp(float3(.10,.17,.16),float3(.23,.29,.22),seed);
    color=lerp(color,rock,stone*.42*smoothstep(.35,1.4,depth)*(1-_Marsh*.5));
    float caustic=abs(noise(float2(x*5-time*.25,depth*9+sin(x*3+time)*.3))-.5);
    color+=float3(.06,.11,.07)*(1-smoothstep(.015,.05,caustic))*exp(-depth*.9)*.35;
    float ripples=streak(float2(x,depth),time*.32,.54)+streak(float2(x+.7,depth*.63+.2),-time*.12,.77)*.45;
    color+=ripples*float3(.18,.28,.24)*exp(-depth*1.2);
    // Broken foam and a narrow surface highlight mark the actual waterline.
    float foam=(1-smoothstep(.012,.04,below))*smoothstep(.30,.65,noise(float2(x*18-time,1)));
    float bank=min(i.uv.x,1-i.uv.x)*width;
    foam+=exp(-bank*27)*step(.45,noise(float2(depth*17,time*.2)))*exp(-depth*3)*.45;
    color=lerp(color,float3(.60,.75,.60),saturate(foam)*.68);
    float leaves=step(.80,hash(floor(float2(x*7-time*.02,depth*23))))*step(.05,depth)*step(depth,.16);
    color=lerp(color,float3(.33,.39,.14),leaves*_Marsh*.65);
    float alpha=smoothstep(0,.012,depth-wave);
    return fixed4(color,alpha);
   }
  ENDCG }
 }
}
