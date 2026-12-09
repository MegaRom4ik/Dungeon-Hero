Shader "Dungeo Hero/Forest Connector" {
    Properties {_MainTex("Connector",2D)="white"{}}
    SubShader {
        Tags {"Queue"="Transparent" "RenderType"="Transparent"}
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct appdata{float4 vertex:POSITION;float2 uv:TEXCOORD0;};
            struct v2f{float4 vertex:SV_POSITION;float2 uv:TEXCOORD0;};
            sampler2D _MainTex;
            v2f vert(appdata v){v2f o;o.vertex=UnityObjectToClipPos(v.vertex);o.uv=v.uv;return o;}
            fixed4 frag(v2f i):SV_Target{
                fixed4 c=tex2D(_MainTex,i.uv);
                float horizontal=smoothstep(0,0.08,i.uv.x)*smoothstep(0,0.08,1-i.uv.x);
                float vertical=smoothstep(0,0.055,i.uv.y)*smoothstep(0,0.055,1-i.uv.y);
                c.a*=horizontal*vertical;return c;
            }
            ENDCG
        }
    }
}
