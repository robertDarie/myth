Shader "ThronesOfMyth/WorldV2Ground"
{
    Properties
    {
        _MainTex ("Painted ground", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
        _Splat ("Use world splat", Float) = 0
        _Tile ("World tiles per unit", Float) = 0.12
        _Sun ("Sunlit meadow", 2D) = "white" {}
        _Shade ("Shaded meadow", 2D) = "white" {}
        _Flower ("Wildflowers", 2D) = "white" {}
        _Dry ("Dry grass", 2D) = "white" {}
        _Rock ("Rocky ground", 2D) = "white" {}
        _Bed ("Riverbed", 2D) = "white" {}
        _Bank ("Riverbank", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Meadow fullforwardshadows
        #pragma target 3.0
        sampler2D _MainTex, _Sun, _Shade, _Flower, _Dry, _Rock, _Bed, _Bank;
        fixed4 _Color;
        float _Splat;
        float _Tile;
        struct Input
        {
            float2 uv_MainTex;
            float3 worldPos;
            float4 color : COLOR;
        };
        float3 Two(sampler2D tex, float2 w)
        {
            float2 a = w * _Tile;
            float2 b = w * (_Tile * 2.07) + float2(13.7, 4.2);
            float n = sin(w.x * 0.23 + 1.7) * sin(w.y * 0.19) * 0.5 + 0.5;
            return lerp(tex2D(tex, a).rgb, tex2D(tex, b).rgb, saturate(n));
        }
        void surf(Input IN, inout SurfaceOutput o)
        {
            float3 albedo;
            if (_Splat < 0.5)
            {
                albedo = tex2D(_MainTex, IN.uv_MainTex).rgb * _Color.rgb;
            }
            else
            {
                float3 meadow = lerp(Two(_Shade, IN.worldPos.xz), Two(_Sun, IN.worldPos.xz), IN.color.a);
                float bedW = saturate(IN.color.r);
                float rockW = saturate(IN.color.g);
                float flowerW = saturate(IN.color.b);
                albedo = meadow;
                albedo = lerp(albedo, Two(_Dry, IN.worldPos.xz), saturate(1.0 - IN.color.a) * (1.0 - bedW) * 0.55);
                albedo = lerp(albedo, Two(_Flower, IN.worldPos.xz), flowerW);
                albedo = lerp(albedo, Two(_Rock, IN.worldPos.xz), rockW);
                float bankW = saturate(1.0 - abs(bedW - 0.42) * 3.2);
                albedo = lerp(albedo, Two(_Bank, IN.worldPos.xz), bankW * (1.0 - step(0.82, bedW)));
                albedo = lerp(albedo, Two(_Bed, IN.worldPos.xz), smoothstep(0.55, 0.92, bedW));
            }
            o.Albedo = albedo;
            o.Alpha = 1;
        }
        half4 LightingMeadow(SurfaceOutput s, half3 lightDir, half atten)
        {
            half ndotl = dot(s.Normal, lightDir);
            half wrap = saturate(ndotl * 0.7 + 0.34);
            return half4(s.Albedo * _LightColor0.rgb * wrap * atten, 1);
        }
        ENDCG
    }
    FallBack "Diffuse"
}
