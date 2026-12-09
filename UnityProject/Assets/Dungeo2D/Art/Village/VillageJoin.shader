Shader "Dungeo Hero/Village Join" {
    Properties {_MainTex("East street",2D)="white"{}}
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
                // Opaque foliage replaces opaque foliage. Broad alpha blending here made ghost trees.
                // Only sky and soil have a wide feather; the detailed middle follows a narrow irregular edge.
                float sky=smoothstep(0.86,0.96,i.uv.y);
                float soil=1-smoothstep(0.27,0.31,i.uv.y);
                float feather=lerp(0.0008,0.014,max(sky,soil));
                float edge=0.036+0.006*sin(i.uv.y*11)+0.002*sin(i.uv.y*27);
                c.a*=smoothstep(edge-feather,edge+feather,i.uv.x);
                return c;
            }
            ENDCG
        }
    }
}
