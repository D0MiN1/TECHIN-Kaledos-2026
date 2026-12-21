using UnityEngine;

public sealed class WinterHud
{
    private Texture2D edges;

    // Normalized coordinates keep the centre clear on both wide and narrow displays.
    private static Texture2D CreateVignette()
    {
        const int size = 128;
        var mask = new Texture2D(size, size, TextureFormat.RGBA32, false)
            { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float u = 2f*x/(size-1)-1, v = 2f*y/(size-1)-1;
            float radius = Mathf.Sqrt(Mathf.Sqrt(u*u*u*u + v*v*v*v));
            float alpha = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.54f, 1.14f, radius));
            mask.SetPixel(x, y, new Color(1,1,1,alpha));
        }
        mask.Apply(false, true);
        return mask;
    }

    public void DrawDamage(WinterVitals vitals)
    {
        if (Event.current.type != EventType.Repaint) return;
        float hit = vitals.HitFlash(Time.unscaledTime);
        if (!vitals.IsHurt && hit <= 0) return;
        if (!edges) edges = CreateVignette();
        var screen = new Rect(0, 0, Screen.width, Screen.height);
        if (hit > 0) WinterUI.Fill(screen, new Color(.96f,.025f,.03f,.32f*hit));
        float low = vitals.IsHurt ? Mathf.Lerp(.78f, .49f, vitals.Health / WinterVitals.LowHealth) : 0;
        var old = GUI.color;
        GUI.color = new Color(.79f,.015f,.052f,Mathf.Max(low, .90f*hit));
        GUI.DrawTexture(screen, edges);
        GUI.color = old;
    }

    public void Dispose()
    {
        if (edges) Object.Destroy(edges);
    }

    public void Draw(WinterSession session, bool english)
    {
        if (Event.current.type != EventType.Repaint) return;
        float hp = session.Vitals.Health;
        float y = Screen.height - 65;
        WinterUI.Fill(new Rect(12,y,194,50), WinterUI.Pine);
        GUI.Label(new Rect(22,y+3,174,25), (english ? "Health  " : "Sveikata  ") + session.Vitals.HealthPercent + "%", WinterUI.Kicker);
        WinterUI.Fill(new Rect(22,y+32,174,5), Color.gray);
        WinterUI.Fill(new Rect(22,y+32,174*hp,5), new Color(1,.44f,.38f));
    }
}
