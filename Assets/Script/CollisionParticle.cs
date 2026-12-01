
using UnityEngine;

public class CollisionParticle : MonoBehaviour
{
    [Header("Particulas")]
    [SerializeField] private GameObject particlePrefab;

    private void OnCollisionEnter(Collision collision)
    {
        // Obtener el punto de contacto
        ContactPoint contact = collision.contacts[0];

        // Instanciar particula
        Instantiate(
            particlePrefab,
            contact.point,
            Quaternion.LookRotation(contact.normal)
        );

        // Desactivar objeto
        gameObject.SetActive(false);
    }
}
