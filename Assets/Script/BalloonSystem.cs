
using UnityEngine;

public class BalloonSystem : MonoBehaviour
{
    public Rigidbody house;
    public Rigidbody[] balloons;

    public float springForce = 20f;
    public float damper = 2f;

    void Start()
    {
        foreach (Rigidbody balloon in balloons)
        {
            SpringJoint joint = balloon.gameObject.AddComponent<SpringJoint>();

            joint.connectedBody = house;
            joint.autoConfigureConnectedAnchor = true;

            joint.spring = springForce;
            joint.damper = damper;
        }
    }
}
