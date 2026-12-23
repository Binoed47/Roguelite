Shader "Courtyard/Hit"
{
    Properties
    {
        [HideInInspector] _Flip ("Flip", Vector) = (1,1,1,1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1,1,1,1)
        [HideInInspector] _Color ("Color", Color) = (1,1,1,1)
        [PerRendererData] _MainTex ("Sprite", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "CanUseSpriteAtlas"="True" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex SpriteVert
            #pragma fragment Flash
            #include "UnitySprites.cginc"

            fixed4 Flash(v2f input) : SV_Target
            {
                fixed alpha = SampleSpriteTexture(input.texcoord).a;
                return fixed4(1, 0.88, 0.58, alpha * 0.85);
            }
            ENDCG
        }
    }
}
