Shader "Custom/UnlitDoubleSidedTexture"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Cull Off   // Render both front and back faces
        Lighting Off
        ZWrite On
        Pass
        {
            SetTexture [_MainTex] { combine texture }
        }
    }
}
