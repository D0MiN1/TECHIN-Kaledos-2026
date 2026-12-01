using UnityEngine;

public static class WinterUI
{
    public static readonly Color Pine = new Color(.043f,.119f,.115f,.98f);
    public static readonly Color Gold = new Color(.94f,.77f,.48f);
    private static readonly Color Ivory = new Color(.97f,.95f,.87f);
    public static GUIStyle Kicker, Title, Body, Button, Selected;
    private static GUIStyle badge;

    public static void Prepare()
    {
        if (Title != null && Button.normal.background != null) return;
        Kicker = Label(12, Gold, FontStyle.Bold);
        Title = Label(29, Ivory, FontStyle.Bold);
        Body = Label(16, Ivory, FontStyle.Normal);
        Body.margin = new RectOffset(2,2,5,7);
        badge = Label(14, Ivory, FontStyle.Normal);
        badge.alignment = TextAnchor.MiddleCenter;
        Button = Label(15, Ivory, FontStyle.Bold);
        Button.alignment = TextAnchor.MiddleCenter;
        Button.padding = new RectOffset(10,10,7,7);
        Button.margin = new RectOffset(2,2,3,3);
        Button.normal.background = Swatch(new Color(.12f,.25f,.235f));
        Button.hover.background = Swatch(new Color(.18f,.34f,.31f));
        Button.hover.textColor = Color.white;
        Button.active.background = Button.hover.background;
        Button.active.textColor = Gold;
        Selected = new GUIStyle(Button);
        Selected.normal.background = Swatch(Gold);
        Selected.normal.textColor = Pine;
    }

    private static GUIStyle Label(int size, Color ink, FontStyle weight)
    {
        var style = new GUIStyle(GUI.skin.label) {fontSize=size,fontStyle=weight,wordWrap=true};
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
