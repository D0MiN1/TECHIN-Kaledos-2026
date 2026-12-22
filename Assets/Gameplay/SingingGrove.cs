using UnityEngine;

// The two doors share a single story event. Both are part of the landscape before navigation is baked.
public sealed class SingingGrove : MonoBehaviour
{
    public Transform[] doors;
    public Vector2[] boundary;
    float lift;
    public bool Open { get; private set; }

    public void Unlock(bool instant)
    {
        Open=true;
        if(instant) Lift(1);
    }

    public void Advance(float dt)
    {
        if(Open && lift<1) Lift(Mathf.Min(1,lift+dt*.75f));
    }

    void Lift(float phase)
    {
        lift=phase;
        foreach(var door in doors)
        {
            var p=door.localPosition;
            p.y=Mathf.SmoothStep(0,4.35f,lift);
            door.localPosition=p;
            // Keep the solid threshold until the branches are clear of the traveller.
            if(lift>=.65f && door.GetChild(0).gameObject.activeSelf)
                door.GetChild(0).gameObject.SetActive(false);
        }
    }

    public bool Contains(Vector3 p)
    {
        bool inside=false;
        for(int i=0,j=boundary.Length-1;i<boundary.Length;j=i++)
        {
            var a=boundary[i]; var b=boundary[j];
            if((a.y>p.z)!=(b.y>p.z) && p.x<(b.x-a.x)*(p.z-a.y)/(b.y-a.y)+a.x)
                inside=!inside;
        }
        return inside;
    }
}
