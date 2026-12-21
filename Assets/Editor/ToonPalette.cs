using UnityEngine;
using UnityEditor;

internal static partial class Atlas
{
    const string ToonDir="Assets/Toon/";
    static Color Hex(string code)
    {
        if(!ColorUtility.TryParseHtmlString("#"+code,out var tint)) throw new System.ArgumentException(code);
        return tint;
    }
    static Material Cel(string name)=>AssetDatabase.LoadAssetAtPath<Material>(ToonDir+"Toon "+name+".mat");

    [MenuItem("TECHIN/Toon/Create missing palette materials")]
    public static void Palette()
    {
        void Surface(string name,string color,string shade,float rim,float shine=0,float glowStrength=0,
                     int finish=0,float sway=0,float threshold=.035f,float gloss=38)
        {
            if(Cel(name)) return;
            var m=new Material(Shader.Find("TECHIN/Toon/Winter Cel"));
            m.SetColor("_BaseColor",Hex(color));
            m.SetColor("_Shade",Hex(shade));
            m.SetFloat("_Threshold",threshold);
            m.SetFloat("_Spec",shine);
            m.SetFloat("_Gloss",gloss);
            m.SetFloat("_Glow",glowStrength);
            m.SetFloat("_Wind",sway);
            m.SetFloat("_Rim",rim);
            m.SetFloat("_Finish",finish);
            m.DisableKeyword("_FINISH_PLAIN");
            m.EnableKeyword("_FINISH_"+new[]{"PLAIN","SNOW","ICE","WATER"}[finish]);
            AssetDatabase.CreateAsset(m,ToonDir+"Toon "+name+".mat");
        }
        Surface("Snow","F2FAFF","868CD9",.09f,.055f,.025f,1);
        Surface("Bough snow","F2FAFF","868CD9",.09f,.055f,.025f,1,.042f);
        Surface("Ice","37CDE5","535BBD",.25f,.76f,.09f,2);
        Surface("Water","1375A8","383496",.25f,.94f,.035f,3);
        Surface("Rock","807EAC","654DA6",.065f);
        Surface("Wood","C67846","995786",.056f);
        Surface("Bark","693B45","814570",.05f);
        Surface("Foliage","167266","434D9B",.066f,0,.022f,0,.042f);
        Surface("Terrain","BEDBFF","837BC5",.035f,.04f,0,1);
        Surface("Metal","FFB83B","C25B58",.18f,.76f,.14f,0,0,.12f,19);
        Surface("Fabric","FFFFFF","8982C3",.094f,.015f,.16f);
        Surface("Crimson","CA3037","A24172",.05f,.05f,.06f);
        Surface("Crystal","46FF97","28589A",.31f,.99f,.87f);
        Surface("Starlight","FFFFFF","5E6AA6",.065f,.08f,.78f);
        Surface("Amber","FFAC38","CF5128",.24f,.5f,1.94f);
        if(!Cel("Sky")) AssetDatabase.CreateAsset(new Material(Shader.Find("TECHIN/Toon/Northern sky")),ToonDir+"Toon Sky.mat");
        if(!Cel("Ink")) AssetDatabase.CreateAsset(new Material(Shader.Find("TECHIN/Toon/Silhouette")),ToonDir+"Toon Ink.mat");
        AssetDatabase.SaveAssets();
    }
}
