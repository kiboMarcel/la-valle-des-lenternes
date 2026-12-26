Shader "Vallee/Rive"
{
    Properties {
        _Atlas("Atlas",2D)="white"{}
        _Tint("Ambiance",Color)=(1,1,1,1)
        _Sun("Soleil",Vector)=(.5,.8,.3,0)
        _Wind("Animation",Float)=1
    }
    SubShader {
        Tags { "RenderType"="Opaque" }
        Pass {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct app { float4 pos:POSITION; float3 normal:NORMAL; float4 color:COLOR; float2 uv:TEXCOORD0; };
            struct data { float4 pos:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; float3 world:TEXCOORD1; };
            sampler2D _Atlas;
            float4 _Tint, _Sun;
            float _Wind;
            data vert(app v) {
                data o;
                o.world=mul(unity_ObjectToWorld,v.pos).xyz;
                o.pos=UnityObjectToClipPos(v.pos);
                o.uv=v.uv;
                float3 n=UnityObjectToWorldNormal(v.normal);
                float diffuse=saturate(dot(n,_Sun.xyz));
                o.color=half4(v.color.rgb*lerp(_Tint.rgb*(.77+.32*diffuse),1,v.color.a),1);
                return o;
            }
            fixed4 frag(data f):SV_Target {
                if(f.uv.x>=0){
                    half4 tex=tex2D(_Atlas,f.uv);
                    clip(tex.a-.38);
                    return half4(tex.rgb*f.color.rgb,1);
                }
                float2 p=f.world.xz;
                if(f.uv.x< -1.5) {
                    float t=_Time.y*_Wind;
                    float wave=sin((p.x-p.y)*18+t*1.8+sin(p.y*2.8+t)) + .45*sin((p.x+p.y)*6+t);
                    f.color.rgb*=.96+.04*wave+.35*smoothstep(1.34,1.44,wave);
                } else {
                    float2 q=floor(p*60+f.world.y*26);
                    float grain=frac(52.982*frac(dot(q,float2(.06711,.00583))));
                    f.color.rgb*=.973+.054*grain;
                }
                return f.color;
            }
            ENDCG
        }
    }
}
