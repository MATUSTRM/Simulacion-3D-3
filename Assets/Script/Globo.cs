
using UnityEngine;

public class Globo : MonoBehaviour
{
    Rigidbody rb;

    [Header("Flotabilidad")]
    public float fuerzaAscenso = 12f;
    public float fuerzaAmortiguacion = 2f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnEnable()
    {
        rb.isKinematic = false;
        rb.useGravity = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    void OnDisable()
    {
        rb.isKinematic = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    void FixedUpdate()
    {
        float fuerza = fuerzaAscenso -
                       rb.linearVelocity.y * fuerzaAmortiguacion;

        rb.AddForce(Vector3.up * fuerza, ForceMode.Force);
    }
}
