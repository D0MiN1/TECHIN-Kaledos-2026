using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class ExplorerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float acceleration = 22f;
    [SerializeField] private float turnSpeed = 540f;
    [SerializeField] private float sprintMultiplier = 1.45f;
    public Animator animator;
    public float Stamina { get; private set; } = 1;
    public float Speed { get; private set; }
    private CharacterController motor;
    private MarketAdventure adventure;
    private IsometricCamera rig;
    private Vector3 spawn, travel;
    private float fall;
    private bool exhausted;
    private void Awake()
    {
        spawn=transform.position;
        motor=GetComponent<CharacterController>();
        adventure=GetComponent<MarketAdventure>() ?? gameObject.AddComponent<MarketAdventure>();
        rig=Camera.main.GetComponent<IsometricCamera>();
    }
    private void Update()
    {
        var kb=Keyboard.current;
        if(kb==null || !rig || adventure.BlocksInput) {travel=Vector3.zero; Speed=0; return;}
        Vector2 input=new Vector2((kb.dKey.isPressed?1:0)-(kb.aKey.isPressed?1:0),
            (kb.wKey.isPressed?1:0)-(kb.sKey.isPressed?1:0));
        bool sprint=kb.leftShiftKey.isPressed && input.sqrMagnitude>0 && !exhausted;
        Vector3 direction=rig.GroundDirection(Vector2.ClampMagnitude(input,1));
        travel=Vector3.MoveTowards(travel,direction*moveSpeed*(sprint?sprintMultiplier:1),acceleration*Time.deltaTime);
        if(travel.sqrMagnitude>.015f)
            transform.rotation=Quaternion.RotateTowards(transform.rotation,Quaternion.LookRotation(travel),turnSpeed*Time.deltaTime);
        Vector3 groundTravel=travel;
        if(motor.isGrounded && Physics.Raycast(transform.position+Vector3.up*.25f,Vector3.down,out var hit,.7f,~0,QueryTriggerInteraction.Ignore)
            && Vector3.Angle(hit.normal,Vector3.up)<=motor.slopeLimit)
            groundTravel=Vector3.ProjectOnPlane(travel,hit.normal).normalized*travel.magnitude;
        fall=motor.isGrounded?-2:fall+Physics.gravity.y*Time.deltaTime;
        motor.Move((groundTravel+Vector3.up*fall)*Time.deltaTime);
        Speed=new Vector2(motor.velocity.x,motor.velocity.z).magnitude;
        Stamina=Mathf.Clamp01(Stamina+(sprint && Speed>moveSpeed*.85f?-.13f:.085f)*Time.deltaTime);
        if(Stamina<=0) exhausted=true;
        if(Stamina>=.22f) exhausted=false;
        if(animator && animator.runtimeAnimatorController) animator.SetFloat("Speed",Speed);
        if(transform.position.y<spawn.y-10){motor.enabled=false;transform.position=spawn;motor.enabled=true;travel=Vector3.zero;fall=0;}
    }
    private void OnGUI()
    {
        if(!adventure || adventure.BlocksMovement) return;
        WinterUI.Prepare();
        WinterUI.Badge(new Rect(16,Screen.height-52,235,32),adventure.T("Ištvermė","Stamina")+"   "+Mathf.RoundToInt(Stamina*100)+"%");
        WinterUI.Fill(new Rect(16,Screen.height-21,235*Stamina,3),WinterUI.Gold);
    }
}

