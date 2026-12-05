Shader "CountyMystery/StationSkyAndWater"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _MotionTime ("Motion Time", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct AppData
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            struct Interpolators
            {
                float4 position : SV_POSITION;
                float2 uv : TEXCOORD0;
                fixed4 color : COLOR;
            };

            sampler2D _MainTex;
            float _MotionTime;

            Interpolators vert(AppData input)
            {
                Interpolators output;
                output.position = UnityObjectToClipPos(input.vertex);
                output.uv = input.uv;
                output.color = input.color;
                return output;
            }

            fixed4 frag(Interpolators input) : SV_Target
            {
                float2 uv = input.uv;
                float t = _MotionTime;

                // Fade the distortion before reaching the station and pole bases.
                float water = 1.0 - smoothstep(0.25, 0.36, uv.y);
                float depth = 1.0 - uv.y;
                float wave = sin(uv.y * 108.0 + uv.x * 12.0 - t * 1.8);
                float crossWave = sin(uv.x * 36.0 + uv.y * 45.0 + t * 1.2);
                float2 rollingWater = float2(wave * 0.006 + crossWave * 0.0026,
                    sin(uv.y * 68.0 - uv.x * 20.0 - t * 1.45) * 0.0035);

                // Translate the upper cloud bank and ease it to a standstill above the wires.
                float sky = smoothstep(0.62, 0.79, uv.y);
                float edge = smoothstep(0.0, 0.10, uv.x) * (1.0 - smoothstep(0.90, 1.0, uv.x));
                float cloudDrift = sin(t * 0.055) * 0.060;
                uv.x += cloudDrift * sky * edge;
                uv += rollingWater * water * (0.55 + depth * 0.45);

                return tex2D(_MainTex, saturate(uv)) * input.color;
            }
            ENDCG
        }
    }
}
