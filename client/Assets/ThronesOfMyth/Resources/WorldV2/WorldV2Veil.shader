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
                // Explored cells are discarded. Unexplored interiors stay opaque.
                // Only the rim facing a clear neighbor feathers, so fog does not punch a hole in each cell.
                float cover = tex2D(_Exploration, i.uv).r;
                clip(cover - 0.08);
                float2 texel = _Exploration_TexelSize.xy;
                float north = tex2D(_Exploration, i.uv + float2(0, texel.y)).r;
                float south = tex2D(_Exploration, i.uv - float2(0, texel.y)).r;
                float east = tex2D(_Exploration, i.uv + float2(texel.x, 0)).r;
                float west = tex2D(_Exploration, i.uv - float2(texel.x, 0)).r;
                float north2 = tex2D(_Exploration, i.uv + float2(0, texel.y * 2)).r;
                float south2 = tex2D(_Exploration, i.uv - float2(0, texel.y * 2)).r;
                float east2 = tex2D(_Exploration, i.uv + float2(texel.x * 2, 0)).r;
                float west2 = tex2D(_Exploration, i.uv - float2(texel.x * 2, 0)).r;
                float2 local = frac(i.uv * _Exploration_TexelSize.zw);
                float dist = 3;
                if (north < 0.5) dist = min(dist, 1.0 - local.y);
                else if (north2 < 0.5) dist = min(dist, 1.0 - local.y + 1.0);
                if (south < 0.5) dist = min(dist, local.y);
                else if (south2 < 0.5) dist = min(dist, local.y + 1.0);
                if (east < 0.5) dist = min(dist, 1.0 - local.x);
                else if (east2 < 0.5) dist = min(dist, 1.0 - local.x + 1.0);
                if (west < 0.5) dist = min(dist, local.x);
                else if (west2 < 0.5) dist = min(dist, local.x + 1.0);
                float fade = smoothstep(0.0, 1.35, dist);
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
