Shader "ThronesOfMyth/WorldV2Water"
{
    Properties
    {
        _MainTex ("Water", 2D) = "white" {}
        _Scroll ("Scroll", Float) = 0.035
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Cull Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Scroll;
            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; float4 color : COLOR; };
            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                o.color = v.color;
                return o;
            }
            fixed4 frag(v2f i) : SV_Target
            {
                float2 uv = i.uv + float2(_Time.y * _Scroll, _Time.y * _Scroll * 0.2);
                fixed3 tex = tex2D(_MainTex, uv).rgb;
                float shore = min(i.uv.y, 1.0 - i.uv.y);
                float foam = smoothstep(0.16, 0.0, shore);
                fixed3 color = i.color.rgb * tex;
                color = lerp(color, fixed3(0.82, 0.95, 0.92), foam * 0.55);
                return fixed4(color, i.color.a);
            }
            ENDCG
        }
    }
    FallBack Off
}
