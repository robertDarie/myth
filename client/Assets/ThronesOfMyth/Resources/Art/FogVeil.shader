Shader "ThronesOfMyth/KingdomVeil" {
 Properties { _Drift("Cloud drift",Float)=1 _Exploration("Unknown sectors",2D)="white"{} }
 SubShader { Tags {"Queue"="Overlay-100" "RenderType"="Transparent"} Blend SrcAlpha OneMinusSrcAlpha ZWrite Off ZTest Always Cull Off
 Pass { CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 struct appdata {float4 vertex:POSITION;float2 uv:TEXCOORD0;};
 struct v2f {float4 pos:SV_POSITION;float2 uv:TEXCOORD0;};
 float _Drift;sampler2D _Exploration;
 v2f vert(appdata v){v2f o;o.pos=UnityObjectToClipPos(v.vertex);o.uv=v.uv;return o;}
 fixed4 frag(v2f i):SV_Target {
 // Point-sampled sectors: undiscovered (opaque), explored-unseen (soft grey), visible (clear).
 float cover=tex2D(_Exploration,i.uv).r;
 clip(cover-.08);
 float2 p=i.uv*80;float t=_Time.y*.025*_Drift;
 float cloud=sin(p.x*.43+sin(p.y*.31)+t)*sin(p.y*.24-t);
 float unknown=saturate((cover-.55)*3.2);
 float memory=saturate((cover-.08)*2.4)*(1-unknown);
 float3 tone=lerp(float3(.18,.24,.28),float3(.10,.16,.20),unknown);
 float alpha=saturate(memory*.48+unknown*1);
 return fixed4(tone+cloud*.018,alpha);
 }
 ENDCG }
 } Fallback Off
}
