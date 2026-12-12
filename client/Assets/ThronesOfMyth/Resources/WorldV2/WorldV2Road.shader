Shader "ThronesOfMyth/WorldV2Road"
{
    Properties
    {
        _MainTex ("Ochre road", 2D) = "white" {}
        _Shoulder ("Road shoulder", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Geometry+1" "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Road fullforwardshadows
        sampler2D _MainTex;
        sampler2D _Shoulder;
        struct Input { float2 uv_MainTex; float4 color : COLOR; };
        void surf(Input IN, inout SurfaceOutput o)
        {
            float side = saturate(abs(IN.uv_MainTex.y - 0.5) * 2.0);
            fixed3 dirt = lerp(tex2D(_MainTex, IN.uv_MainTex).rgb, tex2D(_Shoulder, IN.uv_MainTex).rgb, side * side);
            float rut = smoothstep(0.08, 0.0, abs(IN.uv_MainTex.y - 0.38)) + smoothstep(0.08, 0.0, abs(IN.uv_MainTex.y - 0.62));
            o.Albedo = dirt * lerp(float3(1.0, 0.96, 0.88), IN.color.rgb, 0.25) * (1.0 - rut * 0.22);
            o.Alpha = 1;
        }
        half4 LightingRoad(SurfaceOutput s, half3 lightDir, half atten)
        {
            half wrap = saturate(dot(s.Normal, lightDir) * 0.65 + 0.42);
            return half4(s.Albedo * _LightColor0.rgb * wrap * atten, 1);
        }
        ENDCG
    }
    FallBack "Diffuse"
}
