Shader "Dungeo Hero/Dragon Attack" {
    Properties {
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
        _Effect ("Mode, time, phase, opacity", Vector) = (0, 0, 0, 1)
        _Seed ("Variation", Float) = 0
    }
    SubShader {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
        Pass {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            float4 _Effect;
            float _Seed;
            struct Vertex { float4 pos : POSITION; float2 uv : TEXCOORD0; };
            struct Fragment { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            Fragment vert(Vertex v) {
                Fragment o;
                o.pos = UnityObjectToClipPos(v.pos);
                o.uv = v.uv;
                return o;
            }

            float hash(float2 p) {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }
            float noise(float2 p) {
                float2 i = floor(p), f = frac(p);
                f = f * f * (3 - 2 * f);
                return lerp(lerp(hash(i), hash(i + float2(1,0)), f.x),
                            lerp(hash(i + float2(0,1)), hash(i + 1), f.x), f.y);
            }
            float detail(float2 p) {
                return noise(p) * .56 + noise(p * 2.09 + 9) * .29 + noise(p * 4.31) * .15;
            }
            float3 fireColor(float heat) {
                float3 flame = lerp(float3(.50,.035,.008), float3(1,.31,.038), saturate(heat * 1.6));
                return lerp(flame, float3(1,.94,.60), smoothstep(.35,.94,heat));
            }

            float4 frag(Fragment i) : SV_Target {
                float2 uv = i.uv;
                float t = _Effect.y, phase = _Effect.z;
                float mode = _Effect.x;
                float alpha, heat;
                float3 col;
                if (mode < .5) { // Fire jet; x runs from the mouth to the end of the plume.
                    float2 flow = float2(uv.x * 12 - t * 13, uv.y * 5 + _Seed);
                    float rough = detail(flow);
                    float center = .50 + .15 * (noise(float2(uv.x * 8 - t * 4, 5)) - .5) * uv.x;
                    float spread = lerp(.058,.46,pow(uv.x,.68));
                    float reach = 1-smoothstep(.77 + rough * .18,1,uv.x);
                    float body = 1 - abs(uv.y - center) / spread;
                    float flame = smoothstep(.02,.42,body + (rough-.5)*1.04) * reach;
                    float smoke = smoothstep(-.20,.31,body + (rough-.56)*1.85) * reach * .5;
                    float streak = detail(float2(uv.x * 17 - t * 16, uv.y * 14 + rough * 2));
                    heat = saturate(body * .48 + rough * .70 + streak * .26 - uv.x * .38);
                    alpha = max(flame, smoke);
                    col = lerp(float3(.24,.10,.075),fireColor(heat),flame / max(.001,alpha));
                } else if (mode < 1.5) { // Shock front: ash rolling above glowing ground debris.
                    float2 p = float2((uv.x - .37) * 2, uv.y);
                    float rough = detail(float2(uv.x * 9+t*3,uv.y*5-t*4));
                    float envelope = 1-length(float2(p.x, (p.y+.15)*1.04));
                    float dust = smoothstep(.07,.42,envelope+(rough-.5)*.9);
                    float hot = smoothstep(.005,.15,p.y) * exp(-p.y*5) * dust;

                    float2 debris = float2(uv.x * 13 + t * 3, uv.y * 7 - t * 4);
                    float2 cell = floor(debris);
                    float fragment = hash(cell);
                    float2 shard = frac(debris)-float2(.27+fragment*.43,.4+fragment*.2);
                    float chip = 1-smoothstep(.10,.19,abs(shard.x)*.82+abs(shard.y+shard.x*.5));
                    chip *= step(.52,fragment) * smoothstep(-.04,.28,envelope);
                    float3 ash = lerp(float3(.19,.12,.13),float3(.54,.40,.34),rough);
                    col = lerp(ash,fireColor(rough+.27),saturate(hot*.94+chip*.81));
                    alpha = max(dust * (.78 - p.y*.39),chip) * smoothstep(0,.05,uv.y);
                } else if (mode < 2.5) { // A jagged, incandescent stone with a turbulent tail.
                    float2 p = float2((uv.x-.15)*4, (uv.y-.5)*2);
                    float rough = detail(float2(uv.x*9+t*9,uv.y*5+_Seed));
                    float tail = smoothstep(.08,.34,1-abs(p.y)/max(.06,.56-uv.x*.47)+(rough-.5)*1.2);
                    tail *= smoothstep(0,.12,uv.x)*(1-smoothstep(.20,1,uv.x));
                    float stone = 1-smoothstep(.62,.72,length(p)+(.5-rough)*.44);
                    float veins = smoothstep(.64,.74,detail(uv*float2(24,11)+_Seed));
                    col = lerp(fireColor(rough * .89 + .42 - uv.x*.39),
                        lerp(float3(.26,.10,.09),float3(1,.78,.42),veins),stone);
                    alpha = max(tail,stone);
                } else if (mode < 3.5) { // Vertical eruption from the crater floor.
                    float sway = (noise(float2(uv.y*6-t*4,_Seed))-.5)*uv.y*.58;
                    float rough = detail(float2(uv.x*8+_Seed,uv.y*5-t*8));
                    float plume = 1 - abs(uv.x-.5-sway) / max(.08,.42-uv.y*.25);
                    float outline = plume + (rough-.51)*1.65;
                    float reach = 1-smoothstep(.4+rough*.42,1,uv.y);
                    alpha = smoothstep(-.18,.52,outline) * reach;
                    col = lerp(float3(.19,.061,.048),fireColor(saturate(plume*.59+rough*.85-uv.y*.46)),
                               smoothstep(-.1,.48,outline));
                } else { // Ground warning / cooling fissures; veins break into the stone texture.
                    float2 p = float2(uv.x * 18+_Seed,uv.y * 3);
                    float a = noise(float2(p.x,0));
                    float b = noise(float2(p.x*1.2,8));
                    float veinDistance = abs(uv.y - (.26 + .30*a + .09*sin(p.x*3)));
                    float branch = abs(uv.y - (.43 + (b-.5)*.73));
                    float crack = 1-smoothstep(.025,.082,veinDistance);
                    crack = max(crack,(1-smoothstep(.009,.044,branch))*smoothstep(.36,.66,a));
                    float glow = exp(-veinDistance*8)*.30;
                    alpha = (crack*.84+glow)*smoothstep(0,.045,uv.x)*(1-smoothstep(.955,1,uv.x));
                    col = fireColor(.49+crack*.31+phase*.16);
                }
                return float4(col, saturate(alpha * _Effect.w));
            }
            ENDCG
        }
    }
}
