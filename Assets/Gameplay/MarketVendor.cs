using UnityEngine;

public sealed class MarketVendor : MonoBehaviour
{
    private Renderer coat;
    private MaterialPropertyBlock highlight;
    public void SetHighlighted(bool selected)
    {
        if (!coat)
        {
            var mesh = transform.Find("Winter coat");
            if (!mesh || !mesh.TryGetComponent(out coat)) return;
        }
        if (!selected) { coat.SetPropertyBlock(null); return; }
        if (highlight == null) highlight = new MaterialPropertyBlock();
        highlight.SetColor("_BaseColor", new Color(.93f,.64f,.22f));
        coat.SetPropertyBlock(highlight);
    }

    [Range(0, 7)] public int stallId;
    public static readonly string[] Names = { "Ona", "Joris", "Rasa", "Matas", "Ieva", "Jonas", "Liepa", "Tomas" };
    public static readonly string[] Shops = { "Kepyklėlė", "Medžio dirbtuvė", "Vilnos krautuvė", "Arbatos namai", "Žvakių dirbtuvė", "Žaislų kioskas", "Eglės puošmenos", "Kalėdų paštas" };
    public static readonly string[] Requests = {
        "Padėsi atpažinti meduolį su cinamonu?", "Gal gali pritvirtinti medinio arkliuko ratą?",
        "Padėsi susitarti dėl šalikų užsakymo?", "Ar rasi žvaigždinį anyžių tarp prieskonių?",
        "Padėsi tiksliai įstatyti dagtį?", "Ar įtikinsi pirkėją išbandyti suktuką?",
        "Ar pastebėsi įskilusį žaisliuką?", "Ar suriši siuntinį taip, kad jis saugiai nukeliautų?" };
    public static readonly string[] Items = { "Cinamoninis meduolis", "Medinis arkliukas", "Vilnonis šalikas", "Žiemos arbata", "Bičių vaško žvakė", "Medinis suktukas", "Eglės žvaigždė", "Šventinis atvirukas" };
    public static readonly int[] Skills = { 0, 1, 2, 0, 1, 2, 0, 1 };
    public int Difficulty => 10 + stallId / 3;
}

