using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public sealed class WinterDisplay : MonoBehaviour
{
    RenderPipelineAsset previous;
    UniversalRenderPipelineAsset pipeline;
    ScriptableRendererFeature occlusion;
    bool originalAO;
    Bloom bloom;
    Camera lens;
    MarketAdventure player;
    WinterSound sound;
    public bool HasAO => occlusion;
    public bool Perspective => !lens.orthographic;
    public void Initialize(MarketAdventure owner)
    {
        player=owner;
        lens=Camera.main;
        previous=QualitySettings.renderPipeline;
        pipeline=Instantiate((UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline);
        QualitySettings.renderPipeline=pipeline;
        foreach(var data in pipeline.rendererDataList)
            if(data) foreach(var feature in data.rendererFeatures)
                if(feature && feature.GetType().Name=="ScreenSpaceAmbientOcclusion") occlusion=feature;
        if(occlusion) originalAO=occlusion.isActive;
        var volume=gameObject.AddComponent<Volume>();
        volume.isGlobal=true; volume.priority=100;
        bloom=volume.profile.Add<Bloom>(true);
        bloom.threshold.Override(.85f);
        sound=gameObject.AddComponent<WinterSound>();
        GameOptions.Read();
        // Keep authored scene lighting until a player selects a profile.
        if (GameOptions.Saved || player.Story) Apply(GameOptions.Current);
        else sound.Mix(GameOptions.Current);
        if(!Application.isEditor) SetScreen(GameOptions.Current);
    }
    public static void SetScreen(GameOptions o) => Screen.SetResolution(o.width,o.height,o.mode);
    public void Apply(GameOptions o)
    {
        QualitySettings.vSyncCount=o.vsync?1:0;
        Application.targetFrameRate=o.vsync?-1:o.fps;
        if (QualitySettings.globalTextureMipmapLimit != o.mip) QualitySettings.globalTextureMipmapLimit=o.mip;
        QualitySettings.lodBias=o.lod;
        pipeline.renderScale=o.scale;
        pipeline.shadowDistance=o.shadowDistance;
        foreach(var light in FindObjectsByType<Light>(FindObjectsInactive.Exclude))
            if(light.type==LightType.Directional) light.shadows=(LightShadows)o.shadows;
        lens.farClipPlane=o.view;
        var cameraData=lens.GetUniversalAdditionalCameraData();
        cameraData.renderPostProcessing=o.post;
        cameraData.antialiasing=o.aa==2?AntialiasingMode.SubpixelMorphologicalAntiAliasing:
            o.aa==1?AntialiasingMode.FastApproximateAntialiasing:AntialiasingMode.None;
        if(occlusion) occlusion.SetActive(o.ao);
        bloom.intensity.Override(o.bloom ? .18f : 0);
        var rig=lens.GetComponent<ExplorerCamera>();
        if(rig) { rig.mouseSensitivity=o.sensitivity; rig.smoothCamera=o.smooth; }
        if(!lens.orthographic) lens.fieldOfView=o.fov;
        player.Supplies.Winter.RefreshWeather();
        sound.Mix(o);
    }
    void OnDestroy()
    {
        if(occlusion) occlusion.SetActive(originalAO);
        if(QualitySettings.renderPipeline==pipeline) QualitySettings.renderPipeline=previous;
        if(pipeline) Destroy(pipeline);
    }
}
