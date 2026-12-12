Shader "ThronesOfMyth/WorldV2Road"
{
    Properties
    {
        _MainTex ("Dirt", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Geometry+1" "RenderType"="Opaque" }
        LOD 200
        CGPROGRAM
        #pragma surface surf Lambert fullforwardshadows
        sampler2D _MainTex;
        struct Input { float2 uv_MainTex; float4 color : COLOR; };
        void surf(Input IN, inout SurfaceOutput o)
        {
            fixed4 dirt = tex2D(_MainTex, IN.uv_MainTex);
            float rut = smoothstep(0.07, 0.0, abs(IN.uv_MainTex.y - 0.38)) + smoothstep(0.07, 0.0, abs(IN.uv_MainTex.y - 0.62));
            o.Albedo = lerp(IN.color.rgb, dirt.rgb, IN.color.a) * (1.0 - rut * 0.16);
            o.Alpha = 1;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
