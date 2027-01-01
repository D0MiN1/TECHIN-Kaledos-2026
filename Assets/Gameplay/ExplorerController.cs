using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class ExplorerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 22f;
    [SerializeField] private float turnSpeed = 540f;
    [SerializeField] private float sprintMultiplier = 1.45f;
    [SerializeField, Min(.1f)] private float jumpHeight = 1.15f;
    [SerializeField, Min(.1f)] private float crouchHeight = 1f;
    [SerializeField] private ExplorerCamera rig;
    public Animator animator;
    public bool IsCrouched { get; private set; }
    private Vector3 standingCenter, avatarScale;
    private Quaternion avatarRest;
    private float standingHeight;
    private readonly Collider[] clearance = new Collider[16];
    public float Speed { get; private set; }
    private CharacterController motor;
    private MarketAdventure adventure;

    private Vector3 spawn, travel;
    private float fall;
    private bool inDeepSnow;
    Transform driftWake;
    float kick;

    void Wade(bool covered,float dt)
    {
        if(!covered || !motor.isGrounded || Speed<.2f || !adventure.Story || !adventure.Story.Trail ||
            !GameOptions.Current.toonAccents || GameOptions.Current.particles<=0)
        {
            if(driftWake && driftWake.gameObject.activeSelf) driftWake.gameObject.SetActive(false);
            kick=0;
            return;
        }
        if(!driftWake) driftWake=adventure.Story.Trail.Figure(null,"Powder curl",transform.position);
        if(kick<=0)
        {
            kick=1;
            driftWake.gameObject.SetActive(true);
            driftWake.SetPositionAndRotation(transform.position+transform.forward*.22f+Vector3.up*.067f,transform.rotation);
            adventure.Supplies.Winter.BlowPowder(driftWake.position);
        }
        float arc=Mathf.Sin(Mathf.PI*kick);
        driftWake.localScale=new Vector3(.69f-.36f*kick,.43f*arc,.5f*arc);
        kick=Mathf.Max(0,kick-dt*(2.5f+.44f*Speed));
    }
    private System.Func<string,bool> hasStoryEvent;
    private void Awake()
    {
        spawn=transform.position;
        motor=GetComponent<CharacterController>();
        adventure=GetComponent<MarketAdventure>() ?? gameObject.AddComponent<MarketAdventure>();
        if (adventure.Story) hasStoryEvent = adventure.Story.HasEvent;
        if (!rig && Camera.main) rig = Camera.main.GetComponent<ExplorerCamera>();
        standingHeight = motor.height;
        standingCenter = motor.center;
        if (animator)
        {
            avatarScale = animator.transform.localScale;
            avatarRest = animator.transform.localRotation;
            // Keep the rig on the packed trail without lowering the physics capsule.
            if (animator.transform.parent == transform && animator.runtimeAnimatorController)
                animator.transform.localPosition -= Vector3.up * Mathf.Max(0, motor.skinWidth - .019f);
            if (!animator.runtimeAnimatorController && !animator.TryGetComponent<TravellerWalk>(out _))
                animator.gameObject.AddComponent<TravellerWalk>();
        }
    }
    public void RestorePosition(Vector3 position, Quaternion rotation)
    {
        motor.enabled = false;
        transform.SetPositionAndRotation(position,rotation);
        motor.enabled = true;
        travel = Vector3.zero;
        fall = 0;
        inDeepSnow = StickySnowdrift.Covers(position) && StickySnowdrift.Definition.Available(hasStoryEvent);
    }

    private void Update()
    {
        if (!motor.enabled || adventure.BlocksInput || Time.timeScale == 0)
        {
            travel = Vector3.zero;
            Speed = 0;
            // Keep gravity long enough to finish a jump if the journey ends in mid-air.
            if (motor.enabled && !motor.isGrounded && adventure.DefeatAge is >= 0 and < 1.85f)
            {
                float dt=Time.unscaledDeltaTime;
                fall=Mathf.Min(0,fall)+Physics.gravity.y*dt;
                motor.Move(Vector3.up*(fall*dt));
            }
            UpdateAnimator();
            return;
        }
        var input = new ExplorerInput(Keyboard.current, Gamepad.current);
        SetCrouch(input.Crouch);
        bool sprint = input.Sprint && input.Move.sqrMagnitude > 0 && !IsCrouched;
        var movement = input.Move;
        if (adventure.Story && adventure.Story.Trail.Reversed) movement.x = -movement.x;
        Vector3 direction = rig ? rig.GroundDirection(movement) : new Vector3(movement.x, 0, movement.y);
        float speed = moveSpeed * (IsCrouched ? .46f : sprint ? sprintMultiplier : input.Walk ? .4f : 1f);
        travel = Vector3.MoveTowards(travel, direction * speed, acceleration * Time.deltaTime);
        if(travel.sqrMagnitude>.015f)
            transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(travel),turnSpeed*Time.deltaTime);
        var drift = StickySnowdrift.Definition;
        bool covered = StickySnowdrift.Covers(transform.position) && drift.Available(hasStoryEvent);
        if (covered != inDeepSnow)
        {
            if (covered)
            {
                adventure.Notify(adventure.T("Klampi pusnis · judėjimas ½", "Deep drift · half speed"));
                if (adventure.Story) drift.Encounter(hasStoryEvent, adventure.Story.Record);
            }
            else if (adventure.Story)
            {
                drift.Complete(hasStoryEvent, adventure.Story.Record);
                if (adventure.Story.Trail.Hound?.LoseScent(7)==true)
                    adventure.Notify(adventure.T("Pusnis paslėpė pėdsakus. Šuo sulėtėjo.",
                        "Powder buried your tracks. The hound has slowed."));
            }
            inDeepSnow = covered;
        }
        if(covered || driftWake) Wade(covered,Time.deltaTime);
        float terrainFactor = covered ? StickySnowdrift.MovementFactor : 1f;
        if(adventure.Story && adventure.Story.Trail.Gift is HeavyGift gift)
            terrainFactor *= gift.SpeedFactor;
        if(adventure.Story && adventure.Story.Trail.Hound is BootHound hound)
            terrainFactor *= hound.SpeedFactor;
        Vector3 groundTravel = travel * terrainFactor;
        var down=Vector3.down;
        if(motor.isGrounded && Physics.Raycast(transform.position+Vector3.up*.25f,Vector3.down,out var hit,.7f,~0,QueryTriggerInteraction.Ignore)
            && Vector3.Angle(hit.normal,Vector3.up)<=motor.slopeLimit)
        {
            groundTravel=Vector3.ProjectOnPlane(groundTravel,hit.normal).normalized*groundTravel.magnitude;
            // Keep the ground contact bias perpendicular to the ramp so it doesn't brake uphill travel.
            if(groundTravel.sqrMagnitude>.01f) down=-hit.normal;
        }
        fall=motor.isGrounded?-2:fall+Physics.gravity.y*Time.deltaTime;
        if (motor.isGrounded && input.Jump && !IsCrouched)
            fall = Mathf.Sqrt(-2f * Physics.gravity.y * jumpHeight);
        var vertical=motor.isGrounded && fall<0 ? down*(-fall) : Vector3.up*fall;
        var collisions = motor.Move((groundTravel + vertical) * Time.deltaTime);
        if ((collisions & CollisionFlags.Above) != 0 && fall > 0) fall = 0;
        Speed=new Vector2(motor.velocity.x,motor.velocity.z).magnitude;
        adventure.Supplies.Winter.Tick(Time.deltaTime);
        UpdateAnimator();
        if(transform.position.y<spawn.y-10){motor.enabled=false;transform.position=spawn;motor.enabled=true;travel=Vector3.zero;fall=0;}
    }
    private void UpdateAnimator()
    {
        if (!animator || !animator.runtimeAnimatorController) return;
        animator.SetFloat("Speed",Speed,.08f,Time.deltaTime);
        animator.SetFloat("Vertical",fall);
        animator.SetBool("Grounded",motor.isGrounded);
        animator.SetBool("Crouched",IsCrouched);
    }

    // The fall clip is authored on level ground. Align only the visible rig with the
    // landing plane, leaving the collision capsule upright for the final gravity step.
    void LateUpdate()
    {
        if(!animator || animator.transform.parent!=transform || !adventure || adventure.DefeatAge<0) return;
        if(!Physics.Raycast(transform.position+Vector3.up*.25f,Vector3.down,out var ground,1,~0,
            QueryTriggerInteraction.Ignore) || ground.normal.y<.62f) return;
        float fallBlend=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.25f,1.4f,adventure.DefeatAge));
        var up=transform.InverseTransformDirection(ground.normal);
        animator.transform.localRotation=Quaternion.Slerp(Quaternion.identity,
            Quaternion.FromToRotation(Vector3.up,up),fallBlend)*avatarRest;
    }

    public void Reach(bool gather)
    {
        if (!animator || !animator.runtimeAnimatorController || !motor.isGrounded) return;
        animator.ResetTrigger("Interact");
        animator.ResetTrigger("Gather");
        animator.SetTrigger(gather?"Gather":"Interact");
    }

    private void SetCrouch(bool requested)
    {
        if (requested == IsCrouched) return;
        if (!requested)
        {
            // Sweep the volume above the current capsule before restoring its full height.
            float radius = motor.radius - .01f;
            Vector3 center = transform.TransformPoint(motor.center);
            Vector3 bottom = center + Vector3.up * (motor.height / 2 - motor.radius);
            Vector3 top = bottom + Vector3.up * (standingHeight - motor.height);
            int count = Physics.OverlapCapsuleNonAlloc(bottom, top, radius, clearance, ~0,
                QueryTriggerInteraction.Ignore);
            if (count == clearance.Length) return;
            for (int i = 0; i < count; i++)
                if (!clearance[i].transform.IsChildOf(transform)) return;
        }
        IsCrouched = requested;
        motor.height = requested ? Mathf.Clamp(crouchHeight, motor.radius * 2, standingHeight) : standingHeight;
        motor.center = standingCenter + Vector3.up * ((motor.height - standingHeight) * .5f);
        if (animator && !animator.runtimeAnimatorController && animator.transform != transform)
            animator.transform.localScale = Vector3.Scale(avatarScale, new Vector3(1, motor.height / standingHeight, 1));
    }

}
