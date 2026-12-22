using UnityEngine;
using UnityEngine.InputSystem;

public sealed class ThirdPersonCamera : ExplorerCamera
{
    public Transform target;
    public float yaw, pitch=14, distance=4.6f;
    public float minDistance=1.6f, maxDistance=8, followTime=.075f;
    public LayerMask obstacles=~0;
    readonly RaycastHit[] hits=new RaycastHit[32];
    Vector3 pivot, velocity;
    float arm, armVelocity;
    ExplorerController actor;
    MarketAdventure menu;
    StoryCampaign story;
    SnowKeeper keeper;
    Renderer[] body;
    bool hidden, tracking, resetting;
    bool framingTitle,looking;

    void FrameBell(Transform bell)
    {
        if(!bell) return;
        framingTitle=true;
        float t=smoothCamera ? Mathf.Sin(Time.unscaledTime*.16f) : 0;
        // Orbit about the real forest bell. Keep the eye on the path on ultrawide displays.
        var turn=Quaternion.Euler(-6.8f,5.4f+1.25f*t,0);
        Lens.fieldOfView=42;
        var centre=bell.position+Vector3.up*2.04f;
        float span=2.53f*Mathf.Min(1.86f,Lens.aspect);
        transform.SetPositionAndRotation(centre-turn*new Vector3(.42f*span,0,6.85f+t*.07f),turn);
    }

    void LeaveTitle()
    {
        if(!framingTitle) return;
        Lens.fieldOfView=GameOptions.Current.fov;
        framingTitle=false;
    }

    protected override CursorLockMode GameplayCursor => CursorLockMode.Locked;
    public override Vector3 GroundDirection(Vector2 input) =>
        Quaternion.Euler(0,yaw,0)*new Vector3(input.x,0,input.y);

    protected override void OnEnable()
    {
        base.OnEnable();
        Lens.orthographic=false;
        Lens.nearClipPlane=.055f;
        tracking=false;
    }

    void Start()
    {
        actor=target.GetComponent<ExplorerController>();
        menu=target.GetComponent<MarketAdventure>();
        story=target.GetComponent<StoryCampaign>();
        body=target.GetComponentsInChildren<Renderer>(true);
        // Add camera-only volumes to the branches, keeping trunk collision and interaction rays unchanged.
        if(target.TryGetComponent<WorldRoute>(out var route) && route.spruce)
        {
            var mesh=route.spruce.GetComponent<MeshFilter>().sharedMesh;
            foreach(var trunk in Object.FindObjectsByType<CapsuleCollider>(FindObjectsInactive.Exclude))
            {
                if(trunk.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh==mesh)
                    ProtectCanopy(trunk.gameObject);
            }
        }
    }

    internal static void ProtectCanopy(GameObject tree)
    {
        if(tree.TryGetComponent<CameraObstacle>(out _)) return;
        tree.AddComponent<CameraObstacle>();
        var canopy=tree.AddComponent<CapsuleCollider>();
        canopy.isTrigger=true;
        canopy.radius=1.08f;
        canopy.height=3.45f;
        canopy.center=Vector3.up*2.15f;
    }

    void ShowBody(bool hide)
    {
        if(hidden==hide) return;
        hidden=hide;
        foreach(var part in body) if(part) part.forceRenderingOff=hide;
    }

    void OnDisable()
    {
        LeaveTitle();
        ShowBody(false);
        UpdateCursor(true);
    }

    void LateUpdate()
    {
        if(!target) return;
        if(keeper==null && story && story.Trail)
            keeper=story.Trail.stops.Find(stop=>stop is SnowKeeper) as SnowKeeper;
        bool paused=Time.timeScale==0 || (menu && menu.BlocksInput);
        bool dialog=keeper?.Asking==true;
        UpdateCursor(paused || dialog);
        if(story && story.State==JourneyState.NewGame)
        {
            tracking=false;
            if(story.Trail && story.Trail.Route)
                FrameBell(story.Trail.Route.bells[0]);
            return;
        }
        LeaveTitle();
        bool ending=menu && menu.DefeatAge>=0;
        if(paused && !ending) { looking=false; return; }
        float dt=ending ? Time.unscaledDeltaTime : Time.deltaTime;
        if(!ending && !dialog && Application.isFocused)
        {
            var pad=Gamepad.current;
            var mouse=Mouse.current;
            // Discard the cursor warp generated when leaving a menu or refocusing the Game view.
            var look=(looking && mouse!=null?mouse.delta.ReadValue():Vector2.zero)*.115f+
                     (pad?.rightStick.ReadValue()??Vector2.zero)*(155*dt);
            if(look.sqrMagnitude>.0001f) resetting=false;
            if(Keyboard.current?.cKey.wasPressedThisFrame==true || pad?.rightStickButton.wasPressedThisFrame==true)
                resetting=true;
            if(resetting)
            {
                float t=smoothCamera?1-Mathf.Exp(-16*dt):1;
                yaw=Mathf.LerpAngle(yaw,target.eulerAngles.y,t);
                pitch=Mathf.Lerp(pitch,14,t);
                distance=4.6f;
                resetting=Mathf.Abs(Mathf.DeltaAngle(yaw,target.eulerAngles.y))>.1f || Mathf.Abs(pitch-14)>.1f;
            }
            else
            {
                yaw=Mathf.Repeat(yaw+look.x*mouseSensitivity,360);
                pitch=Mathf.Clamp(pitch-look.y*mouseSensitivity,-32,72);
            }
            float wheel=mouse?.scroll.ReadValue().y??0;
            distance=Mathf.Clamp(distance-(wheel==0?0:Mathf.Sign(wheel)*.55f)
                -(pad?.dpad.y.ReadValue()??0)*dt*4,minDistance,maxDistance);
        }
        looking=!ending && !dialog && Application.isFocused;
        var anchor=target.position+Vector3.up*(actor && actor.IsCrouched ? .82f:1.45f);
        if(ending)
        {
            float t=Mathf.SmoothStep(0,1,Mathf.Clamp01(menu.DefeatAge/1.85f));
            anchor=Vector3.Lerp(anchor,target.position+Vector3.up*.13f+target.forward*.38f,t);
            float blend=1-Mathf.Exp(-2.8f*dt);
            pitch=Mathf.Lerp(pitch,29,blend);
            distance=Mathf.Lerp(distance,3.55f,blend);
            if(smoothCamera) yaw=Mathf.LerpAngle(yaw,target.eulerAngles.y+65,blend);
        }
        bool snap=!smoothCamera || !tracking || (pivot-anchor).sqrMagnitude>16;
        if(snap) { pivot=anchor; velocity=Vector3.zero; }
        else pivot=Vector3.SmoothDamp(pivot,anchor,ref velocity,followTime,Mathf.Infinity,dt);
        tracking=true;
        var rotation=Quaternion.Euler(pitch,yaw,0);
        Vector3 back=rotation*Vector3.back;
        float halfHeight=Lens.nearClipPlane*Mathf.Tan(Lens.fieldOfView*Mathf.Deg2Rad*.5f);
        float radius=.09f+halfHeight*Mathf.Sqrt(1+Lens.aspect*Lens.aspect);
        var lag=pivot-anchor;
        if(lag.sqrMagnitude>.00001f)
            pivot=anchor+lag.normalized*Clearance(anchor,lag.normalized,lag.magnitude,radius);
        float limit=Clearance(pivot,back,distance,radius);
        if(snap || limit<=arm) { arm=limit; armVelocity=0; }
        else arm=Mathf.SmoothDamp(arm,limit,ref armVelocity,.14f,Mathf.Infinity,dt);
        // Slide toward the shoulder as the arm retracts, without crossing the adjacent wall.
        var position=pivot+back*arm;
        if(arm<2.6f)
        {
            var right=rotation*Vector3.right;
            float offset=.53f*Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.6f,1,arm));
            position+=right*Clearance(position,right,offset,radius);
            var ray=position-anchor;
            if(ray.sqrMagnitude>.0001f)
                position=anchor+ray.normalized*Clearance(anchor,ray.normalized,ray.magnitude,radius);
        }
        transform.SetPositionAndRotation(position,rotation);
        ShowBody(!ending && arm<(hidden ? .82f:.7f));
    }

    float Clearance(Vector3 from,Vector3 direction,float length,float radius)
    {
        int count=Physics.SphereCastNonAlloc(from,radius,direction,hits,length,obstacles,QueryTriggerInteraction.Collide);
        for(int i=0;i<count;i++)
            if(!hits[i].transform.IsChildOf(target) &&
               (!hits[i].collider.isTrigger || hits[i].collider.TryGetComponent<CameraObstacle>(out _)))
                length=Mathf.Min(length,Mathf.Max(0,hits[i].distance-.025f));
        return length;
    }
}
