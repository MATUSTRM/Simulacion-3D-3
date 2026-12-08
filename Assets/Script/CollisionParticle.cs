using UnityEngine;
using UnityEngine.Rendering;

public class CollisionParticle : MonoBehaviour
{
    [Header("Particulas")]
    [SerializeField] private ParticleSystem particleEffect;

    [Header("Sonido")]
    [SerializeField] private AudioClip collisionSound;
    [SerializeField] private float volume = 1f;

    private void OnCollisionEnter(Collision collision)
    {
        // Guardar posicion y rotacion de la pelota
        Vector3 posicion = transform.position;
        Quaternion rotacion = transform.rotation;

        // Separar particulas de la pelota
        particleEffect.transform.SetParent(null);

        // Mantener posicion y rotacion de la pelota
        particleEffect.transform.SetPositionAndRotation(
            posicion,
            rotacion
        );

        // Reproducir particulas
        particleEffect.Play();

        // Reproducir sonido
        if (collisionSound != null)
            AudioSource.PlayClipAtPoint(
                collisionSound,
                posicion,
                volume
            );
        if (collisionSound == null)
            return;
        
        // Desactivar pelota
        gameObject.SetActive(false);
    }
}