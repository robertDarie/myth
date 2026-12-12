Shader "ThronesOfMyth/WorldV2Veil"
{
    Properties
    {
        _Drift ("Cloud drift", Float) = 1
        _Exploration ("Unknown sectors", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Overlay-100" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        ZTest Always
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };
            float _Drift;
            sampler2D _Exploration;
            float4 _Exploration_TexelSize;
            v2f vert(appdata v) { v2f o; o.pos = UnityObjectToClipPos(v.vertex); o.uv = v.uv; return o; }
            fixed4 frag(v2f i) : SV_Target
            {
                // Explored cells are discarded. Distance is measured to the nearest explored cell.
                // The feather stays inside the unexplored side, so a hidden army in a cell interior stays covered.
                float cover = tex2D(_Exploration, i.uv).r;
                clip(cover - 0.08);
                float2 texel = _Exploration_TexelSize.xy;
                float2 grid = i.uv * _Exploration_TexelSize.zw;
                float best = 4.0;
                for (int iy = -2; iy <= 2; iy++)
                {
                    for (int ix = -2; ix <= 2; ix++)
                    {
                        float sample = tex2Dlod(_Exploration, float4(i.uv + float2(ix, iy) * texel, 0, 0)).r;
                        if (sample < 0.5)
                        {
                            float2 cell = floor(grid) + float2(ix, iy) + 0.5;
                            best = min(best, length(grid - cell));
                        }
                    }
                }
                float fade = best > 3.5 ? 1.0 : smoothstep(0.35, 0.95, best);
                float unknown = saturate(cover) * fade;
                float2 p = i.uv * 48;
                float t = _Time.y * 0.02 * _Drift;
                float cloud = sin(p.x * 0.37 + sin(p.y * 0.29) + t) * sin(p.y * 0.21 - t);
                float3 tone = lerp(float3(0.20, 0.28, 0.32), float3(0.13, 0.20, 0.24), unknown);
                return fixed4(tone + cloud * 0.02, unknown);
            }
            ENDCG
        }
    }
    FallBack Off
}
