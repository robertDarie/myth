Shader "ThronesOfMyth/WorldV2Road"
{
    Properties
    {
        _MainTex ("Ochre road", 2D) = "white" {}
        _Shoulder ("Road shoulder", 2D) = "white" {}
        _DebugNormals ("Diagnostic normals", Float) = 0
    }
    SubShader
    {
        // After the meadow, before cutout sprites. Shoulder alpha lets the meadow
        // show through the painted edge. Cull stays on so a downward ribbon is not drawn.
        Tags { "Queue"="Geometry+1" "RenderType"="Transparent" }
        LOD 200
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite On
            ZTest LEqual
            Cull Back
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "Lighting.cginc"
            sampler2D _MainTex;
            sampler2D _Shoulder;
            float _DebugNormals;
            struct appdata
            {
                float4 vertex : POSITION;
                float3 normal : NORMAL;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
                float3 normal : TEXCOORD1;
            };
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                o.normal = UnityObjectToWorldNormal(v.normal);
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float edge = saturate(abs(i.uv.y - 0.5) * 2.0);
                fixed4 road = tex2D(_MainTex, i.uv);
                fixed4 shoulder = tex2D(_Shoulder, i.uv);
                float mix = smoothstep(0.18, 0.72, edge);
                fixed3 dirt = lerp(road.rgb, shoulder.rgb, mix);
                float rut = smoothstep(0.08, 0.0, abs(i.uv.y - 0.38)) + smoothstep(0.08, 0.0, abs(i.uv.y - 0.62));
                dirt *= lerp(float3(1.0, 0.97, 0.90), i.color.rgb, 0.15);
                dirt *= (1.0 - rut * 0.22);
                // Painted shoulder alpha cuts only the outer band. The traveled center stays solid.
                float coverage = lerp(1.0, shoulder.a, smoothstep(0.40, 0.94, edge));
                half3 n = normalize(i.normal);
                if (_DebugNormals > 0.5) return fixed4(n.y > 0.0 ? float3(0.15, 0.85, 0.25) : float3(0.9, 0.12, 0.1), 1);
                half wrap = saturate(dot(n, _WorldSpaceLightPos0.xyz) * 0.65 + 0.42);
                half3 ambient = ShadeSH9(half4(n, 1.0));
                return fixed4(dirt * (_LightColor0.rgb * wrap + ambient), coverage);
            }
            ENDCG
        }
    }
    FallBack "Diffuse"
}
