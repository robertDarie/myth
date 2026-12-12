Shader "ThronesOfMyth/WorldV2Water"
{
    Properties
    {
        _MainTex ("Water modulator", 2D) = "white" {}
        _Shallow ("Shallow water", 2D) = "white" {}
        _Deep ("Deep water", 2D) = "white" {}
        _Foam ("Foam", 2D) = "white" {}
        _Scroll ("Scroll", Float) = 0.035
        _Authored ("Use painted water", Float) = 0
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
            sampler2D _Shallow;
            sampler2D _Deep;
            sampler2D _Foam;
            float _Scroll;
            float _Authored;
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
                float shore = min(i.uv.y, 1.0 - i.uv.y);
                float center = saturate(1.0 - abs(i.uv.y * 2.0 - 1.0));
                fixed3 painted = lerp(tex2D(_Shallow, uv).rgb, tex2D(_Deep, uv).rgb, smoothstep(0.15, 0.8, center));
                fixed3 modulated = i.color.rgb * tex2D(_MainTex, uv).rgb;
                fixed3 color = _Authored > 0.5 ? painted : modulated;
                float foam = smoothstep(0.18, 0.0, shore);
                fixed4 foamTex = tex2D(_Foam, uv * 1.7);
                color = lerp(color, foamTex.rgb, foam * foamTex.a);
                return fixed4(color, i.color.a);
            }
            ENDCG
        }
    }
    FallBack Off
}
