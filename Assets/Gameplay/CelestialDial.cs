using System.Collections;
using UnityEngine;

// The pedestal and interaction point never rotate. Only the gnomon moves.
[DisallowMultipleComponent]
public sealed class CelestialDial : MonoBehaviour
{
    public Transform pointer;
    public Renderer face;
    public Quaternion mount;
    public float rest;
    public int lightSlot;
    public bool Turning { get; private set; }
    MaterialPropertyBlock pigment;
    static readonly int Glow=Shader.PropertyToID("_Glow");

    static readonly int Pigment=Shader.PropertyToID("_BaseColor");

    void Pose(float angle,float glow)
    {
        pointer.localRotation=mount*Quaternion.AngleAxis(angle,Vector3.forward);
        pigment??=new MaterialPropertyBlock();
        pigment.SetFloat(Glow,glow);
        pigment.SetColor(Pigment,Color.Lerp(new Color(.2f,.155f,.29f),Color.white,glow/.78f));
        face.SetPropertyBlock(pigment,lightSlot);
    }

    public void Restore(bool aligned)
    {
        StopAllCoroutines();
        Turning=false;
        Pose(aligned?0:rest,aligned?1.6f:.78f);
    }

    public void Turn(bool correct)
    {
        if(!Turning) StartCoroutine(Animate(correct));
    }

    IEnumerator Animate(bool correct)
    {
        Turning=true;
        float age=0;
        const float duration=1.18f;
        while(age<duration)
        {
            yield return null;
            if(Time.timeScale==0) continue;
            age+=Time.deltaTime;
            float t=Mathf.Clamp01(age/duration);
            float alignment=Mathf.SmoothStep(0,1,t/.66f);
            float recoil=Mathf.SmoothStep(0,1,(t-.66f)/.34f);
            float angle=correct?Mathf.Lerp(rest,-4,alignment)*(1-recoil):
                Mathf.Lerp(rest,0,alignment*(1-recoil));
            float glow=correct?.78f+alignment*1.6f-recoil*.78f:
                Mathf.Lerp(.78f,0,alignment*(1-recoil));
            Pose(angle,glow);
        }
        Pose(correct?0:rest,correct?1.6f:.78f);
        Turning=false;
    }

    void OnDisable()
    {
        if(Turning) Restore(GetComponent<SupplyTarget>().Activated);
    }
}
