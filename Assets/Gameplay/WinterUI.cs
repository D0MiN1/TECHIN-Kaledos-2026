using UnityEngine;

public static class WinterUI
{
    public static readonly Color Pine = new Color(.039f,.082f,.16f,.97f);
    public static readonly Color Gold = new Color(.94f,.77f,.48f);
    private static readonly Color Ivory = new Color(.97f,.95f,.87f);
    public static GUIStyle Kicker, Title, Body, Button, Selected;
    private static GUIStyle badge;
    static Font regular,book;

    public static void Prepare()
    {
        if (Title != null && Title.font && Button.normal.background != null) return;
        if(!regular) regular=Font.CreateDynamicFontFromOSFont(new[]{"Segoe UI","Arial"},18);
        if(!book) book=Font.CreateDynamicFontFromOSFont(new[]{"Georgia","Cambria","Times New Roman"},36);
        Kicker = Label(12, Gold, FontStyle.Bold);
        Title = Label(33, Ivory, FontStyle.Normal);
        Title.font = book;
        Body = Label(16, Ivory, FontStyle.Normal);
        Body.margin = new RectOffset(2,2,5,7);
        badge = Label(14, Ivory, FontStyle.Normal);
        badge.alignment = TextAnchor.MiddleCenter;
        Button = Label(15, Ivory, FontStyle.Bold);
        Button.alignment = TextAnchor.MiddleCenter;
        Button.padding = new RectOffset(10,10,7,7);
        Button.margin = new RectOffset(2,2,3,3);
        Button.normal.background = Swatch(new Color(.086f,.164f,.277f));
        Button.hover.background = Swatch(new Color(.15f,.28f,.42f));
        Button.hover.textColor = Color.white;
        Button.active.background = Button.hover.background;
        Button.active.textColor = Gold;
        Selected = new GUIStyle(Button);
        Selected.normal.background = Swatch(Gold);
        Selected.normal.textColor = Pine;
    }

    private static GUIStyle Label(int size, Color ink, FontStyle weight)
    {
        var style = new GUIStyle(GUI.skin.label) {font=regular,fontSize=size,fontStyle=weight,wordWrap=true};
        style.normal.textColor = ink;
        return style;
    }

    private static Texture2D Swatch(Color colour)
    {
        var tex = new Texture2D(1,1) {hideFlags=HideFlags.HideAndDontSave};
        tex.SetPixel(0,0,colour);
        tex.Apply();
        return tex;
    }

    public static void Fill(Rect area, Color colour)
    {
        var old = GUI.color;
        GUI.color = colour;
        GUI.DrawTexture(area,Texture2D.whiteTexture);
        GUI.color = old;
    }

    public static void Badge(Rect area, string text)
    {
        Fill(area,Pine);
        Fill(new Rect(area.x,area.y,2,area.height),Gold);
        GUI.Label(area,text,badge);
    }
}
