Shader "SUIF/Showcase/InventoryIconEffect"
{
    Properties
    {
        [HideInInspector] _MainTex ("Texture", 2D) = "white" {}
        _ScanlineDensity ("Scanline Density", Float) = 28.0
        _ScanlineStrength ("Scanline Strength", Range(0, 1)) = 0.22
        _GlowStrength ("Glow Strength", Range(0, 2)) = 0.35
    }

    SubShader
    {
        Tags
        {
            "Queue" = "Transparent"
            "IgnoreProjector" = "True"
            "RenderType" = "Transparent"
            "PreviewType" = "Plane"
        }

        Cull Off
        Lighting Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "Internal/UnityUIE.cginc"

            float _ScanlineDensity;
            float _ScanlineStrength;
            float _GlowStrength;

            v2f vert(appdata_t v)
            {
                return uie_std_vert(v);
            }

            fixed4 frag(v2f IN) : SV_Target
            {
                fixed4 col = uie_std_frag(IN);
                float scan = 0.5 + 0.5 * sin(IN.pos.y * 1.15);
                float mod = 1.0 - _ScanlineStrength * (1.0 - scan);
                col.rgb *= mod * (1.0 + _GlowStrength * 0.25);
                return col;
            }
            ENDCG
        }
    }
}
