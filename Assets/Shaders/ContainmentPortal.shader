Shader "Custom/ContainmentPortal"
{
    Properties
    {
        [HDR] _CoreColor ("Core Color", Color) = (0.025,0.005,0.06,1)
        [HDR] _EnergyColor ("Energy Color", Color) = (0.65,0.12,2.5,1)
        [HDR] _RimColor ("Rim Color", Color) = (2.2,0.65,4,1)
        _Speed ("Swirl Speed", Range(0,3)) = 0.65
        _Twist ("Twist", Range(0,12)) = 5
        _Instability ("Instability", Range(0,1)) = 0.35
        _Brightness ("Brightness", Range(0,5)) = 1.5
        _Opening ("Opening", Range(0,1)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Tags { "LightMode"="SRPDefaultUnlit" }
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _CoreColor, _EnergyColor, _RimColor;
                float _Speed, _Twist, _Instability, _Brightness, _Opening;
            CBUFFER_END
            struct Attributes { float4 positionOS : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 positionCS : SV_POSITION; float2 uv : TEXCOORD0; };
            Varyings vert(Attributes v)
            {
                Varyings o;
                o.positionCS = TransformObjectToHClip(v.positionOS.xyz);
                o.uv = v.uv;
                return o;
            }
            float hash21(float2 p) { return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453); }
            float noise2(float2 p)
            {
                float2 i=floor(p), f=frac(p); f=f*f*(3-2*f);
                return lerp(lerp(hash21(i),hash21(i+float2(1,0)),f.x),lerp(hash21(i+float2(0,1)),hash21(i+1),f.x),f.y);
            }
            float fbm(float2 p)
            {
                return noise2(p)*0.55+noise2(p*2.03+13.7)*0.27+noise2(p*4.13-7.2)*0.13;
            }
            half4 frag(Varyings i) : SV_Target
            {
                float2 p=i.uv*2-1;
                float opening=max(_Opening,0.001);
                float r=length(p)/opening;
                float a=atan2(p.y,p.x+0.000001);
                float t=_Time.y*_Speed;
                float wobble=_Instability*0.045*(sin(a*9+t*3)+0.5*sin(a*17-t*4));
                float edge=0.94+wobble;
                float mask=1-smoothstep(edge-0.035,edge+0.015,r);
                float theta=a+_Twist*(1-r)-t;
                float2 q=float2(cos(theta),sin(theta))*r;
                float n=fbm(q*6+float2(t*0.2,-t*0.13));
                float arms=pow(saturate(0.5+0.5*sin(theta*5+r*12+n*8)),3);
                float body=smoothstep(0.14,0.65,r)*(0.15+0.85*arms)*n;
                float rim=exp(-pow((r-(edge-0.045))*34,2));
                float pulse=0.85+0.15*sin(t*5+n*8);
                float3 col=_CoreColor.rgb+_EnergyColor.rgb*body*1.9+_RimColor.rgb*rim*pulse;
                return half4(col*_Brightness,mask*smoothstep(0.001,0.025,_Opening));
            }
            ENDHLSL
        }
    }
}
