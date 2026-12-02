using UnityEngine;

public sealed class WinterHud
{
    private static readonly string[] lt = { "Sveikata","Šiluma","Ištvermė","Alkis","Troškulys","Nuovargis" };
    private static readonly string[] en = { "Health","Warmth","Stamina","Hunger","Thirst","Fatigue" };
    private static readonly string[] skiesLt = { "Giedra","Snygis","Pūga","Vėjas","Rūkas" };
    private static readonly string[] skiesEn = { "Clear","Snow","Blizzard","Wind","Fog" };
    private static readonly Color safe = new(.46f,.78f,.68f), alert = new(.95f,.48f,.33f);
    private string header;
    private int previousMinute = -1, previousTemp, previousSky;
    private bool previousEnglish, previousInside;
    public void Draw(WinterSession session, float stamina, bool english)
    {
        if (Event.current.type != EventType.Repaint) return;
        var v = session.Vitals;
        int minute = 1440 - Mathf.CeilToInt(v.MinutesLeft);
        int temp = Mathf.RoundToInt(v.FeelsLike);
        if (minute != previousMinute || temp != previousTemp || previousSky != (int)session.Sky ||
            previousInside != session.Inside || previousEnglish != english)
        {
            previousMinute = minute; previousTemp = temp; previousSky = (int)session.Sky;
            previousInside = session.Inside; previousEnglish = english;
            string place = session.Inside ? (english ? "Cabin" : "Trobelė") : (english ? skiesEn : skiesLt)[previousSky];
            header = $"{minute/60:00}:{minute%60:00}   {place}   {temp:+0;-0;0} °C";
        }
        float width = Mathf.Min(312, Screen.width-20);
        float y = Screen.height - 105;
        if (v.Warmth <= session.Balance.criticalWarmth)
            WinterUI.Badge(new Rect(10,y-30,width,28), english ? "Freezing! Find shelter or light a fire." : "Šąli! Ieškok pastogės arba užkurk laužą.");
        WinterUI.Fill(new Rect(10,y,width,95), WinterUI.Pine);
        GUI.Label(new Rect(18,y+3,width-16,21),header,WinterUI.Kicker);
        for (int i = 0; i < 6; i++)
        {
            float value = i switch { 0=>v.Health, 1=>v.Warmth, 2=>stamina, 3=>v.Hunger, 4=>v.Thirst, _=>v.Fatigue };
            float w = (width-28)/3;
            float x = 18+(i%3)*(w+5), top = y+24+(i/3)*32;
            GUI.Label(new Rect(x,top,w,21),(english ? en : lt)[i],WinterUI.Kicker);
            WinterUI.Fill(new Rect(x,top+20,w,4), Color.gray);
            bool danger = i == 1 ? value <= session.Balance.criticalWarmth : i < 3 ? value < .25f : value > .75f;
            WinterUI.Fill(new Rect(x,top+20,w*value,4),danger ? alert : safe);
        }
    }
}
