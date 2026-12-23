Shader "Ridge/Ink" { SubShader { Pass { Cull Off ZWrite Off ZTest Always Blend SrcAlpha OneMinusSrcAlpha
CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
struct v2f {float4 p:SV_POSITION; fixed4 col:COLOR;};
v2f vert(float4 p:POSITION,fixed4 c:COLOR){v2f o;o.p=UnityObjectToClipPos(p);o.col=c;return o;}
fixed4 frag(v2f i):SV_Target{return i.col;}
ENDCG
} } }
