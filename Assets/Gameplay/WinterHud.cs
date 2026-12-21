using UnityEngine;

public sealed class WinterHud
{
    public void Draw(WinterSession session, bool english)
    {
        if (Event.current.type != EventType.Repaint) return;
        float hp = session.Vitals.Health;
        float y = Screen.height - 65;
        WinterUI.Fill(new Rect(12,y,194,50), WinterUI.Pine);
        GUI.Label(new Rect(22,y+3,174,25), (english ? "Health  " : "Sveikata  ") + Mathf.CeilToInt(hp*100) + "%", WinterUI.Kicker);
        WinterUI.Fill(new Rect(22,y+32,174,5), Color.gray);
        WinterUI.Fill(new Rect(22,y+32,174*hp,5), new Color(1,.44f,.38f));
    }
}
