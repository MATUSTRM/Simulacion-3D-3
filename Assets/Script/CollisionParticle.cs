using UnityEngine;

public class CollisionParticle : MonoBehaviour
{
    [Header("Particulas")]
    [SerializeField] private GameObject particlePrefab;

    [Header("Sonido")]
    [SerializeField] private AudioClip collisionSound;
    [SerializeField] private float volume = 1f;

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

        // Reproducir sonido en el punto de colision
        if (collisionSound != null)
            AudioSource.PlayClipAtPoint(collisionSound, contact.point, volume);

        // Desactivar objeto
        gameObject.SetActive(false);
    }
}