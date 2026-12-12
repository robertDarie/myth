Shader "ThronesOfMyth/WorldV2Ground"
{
    Properties
    {
        _MainTex ("Painted ground", 2D) = "white" {}
        _Color ("Tint", Color) = (1,1,1,1)
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Meadow fullforwardshadows
        sampler2D _MainTex;
        fixed4 _Color;
        struct Input { float2 uv_MainTex; };
        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
            o.Albedo = c.rgb;
            o.Alpha = 1;
        }
        // Keep most of the painted albedo. A full Lambert term was flattening the meadow into one green.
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
