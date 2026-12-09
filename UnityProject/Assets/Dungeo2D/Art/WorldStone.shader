Shader "Dungeo Hero/World Stone" {
    Properties {
        _MainTex("Sprite",2D)="white"{}
        _Tint("Stone tint",Color)=(0.76,0.84,0.94,1)
        _Saturation("Saturation",Range(0,1))=0.22
    }
    SubShader {
        Tags {"Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True"}
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
            struct v2f {float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;fixed4 color:COLOR;};
            sampler2D _MainTex;fixed4 _Tint;float _Saturation;
            v2f vert(appdata v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;o.color=v.color;return o;}
            fixed4 frag(v2f i):SV_Target {
                fixed4 c=tex2D(_MainTex,i.uv)*i.color;
                float value=dot(c.rgb,float3(0.299,0.587,0.114));
                c.rgb=lerp(value.xxx,c.rgb,_Saturation)*_Tint.rgb*1.3;c.a*=_Tint.a;return c;
            }
            ENDCG
        }
    }
}
