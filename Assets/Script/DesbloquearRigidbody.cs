using UnityEngine;

public class DesbloquearRigidbody : MonoBehaviour
{
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.GetComponent<damageable>() != null)
        {
            rb.isKinematic = false;
        }
    }
}
