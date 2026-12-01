using UnityEngine;

[ExecuteAlways, RequireComponent(typeof(TextMesh))]
public sealed class WorldSignAtlas : MonoBehaviour
{
    TextMesh lettering;
    Renderer signRenderer;
    MaterialPropertyBlock properties;
    void OnEnable()
    {
        lettering = GetComponent<TextMesh>();
        signRenderer = GetComponent<Renderer>();
        properties = new MaterialPropertyBlock();
        Font.textureRebuilt += Refresh;
        Refresh(lettering.font);
    }
    void OnDisable() => Font.textureRebuilt -= Refresh;
    void Refresh(Font font)
    {
        if (!font || font != lettering.font || !font.material.mainTexture) return;
        signRenderer.GetPropertyBlock(properties);
        properties.SetTexture("_MainTex", font.material.mainTexture);
        signRenderer.SetPropertyBlock(properties);
    }
}
