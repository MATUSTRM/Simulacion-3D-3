using UnityEngine;

public class damageable : MonoBehaviour
{
    public float damage = 10f;
    

    private void OnCollisionEnter(Collision collision)
    {
        Health health = collision.gameObject.GetComponent<Health>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }
    }
}