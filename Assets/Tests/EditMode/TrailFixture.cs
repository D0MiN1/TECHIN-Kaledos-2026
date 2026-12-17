using System.Collections;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TestTools;

public abstract class TrailFixture
{
    protected StoryCampaign story;
    protected TrailStop station;
    protected void Place(float x,float z) => story.Trail.Move(ChallengeTrail.Center(station.Number)+new Vector3(x,0,z));
    protected void Open(int number)
    {

        story=Object.FindAnyObjectByType<StoryCampaign>();
        story.Begin();
        station=story.Trail.stops.Find(s=>s.Number==number);
        Place(0,0);
    }
}
