using UnityEngine;

// The model's boots and mittens are separate rigid meshes. Rotate each pair about a shared joint.
public sealed class TravellerWalk : MonoBehaviour
{
    private readonly Transform[] joints = new Transform[4];
    private ExplorerController player;
    private CharacterController motor;
    private float phase, blend;

    private void Start()
    {
        player = GetComponentInParent<ExplorerController>();
        motor = player.GetComponent<CharacterController>();
        for (int i = 0; i < joints.Length; i++)
        {
            bool leg = i < 2;
            float side = i % 2 == 0 ? -1 : 1;
            var joint = new GameObject((leg ? "Hip " : "Shoulder ") + (side < 0 ? "L" : "R")).transform;
            joint.SetParent(transform, false);
            joint.localPosition = new Vector3(side * (leg ? .13f : .29f), leg ? .82f : 1.41f, 0);
            joints[i] = joint;
            for (int j = transform.childCount - 1; j >= 0; j--)
            {
                var part = transform.GetChild(j);
                bool match = leg ? part.name == "Trouser leg" || part.name == "Boot"
                                 : part.name == "Sleeve" || part.name == "Mitten";
                if (match && Mathf.Sign(part.localPosition.x) == side) part.SetParent(joint, true);
            }
        }
    }

    private void LateUpdate()
    {
        float speed = motor.isGrounded ? player.Speed : 0;
        blend = Mathf.MoveTowards(blend, Mathf.Clamp01(speed / 3), Time.deltaTime * 8);
        phase = Mathf.Repeat(phase + Mathf.Sqrt(speed) * 5.3f * Time.deltaTime, 2 * Mathf.PI);
        float swing = Mathf.Sin(phase) * blend;
        float stride = player.IsCrouched ? 17 : Mathf.Lerp(24, 38, speed / 7);
        for (int i = 0; i < joints.Length; i++)
        {
            float angle = swing * (i < 2 ? stride : -stride * .75f);
            joints[i].localRotation = Quaternion.Euler(i % 2 == 0 ? angle : -angle, 0, 0);
        }
    }
}
