
using UnityEngine;

public class damageable : MonoBehaviour
{
    public float damage = 10f;


    void OnTriggerEnter(Collider other)
    {
        Health health = other.gameObject.GetComponent<Health>();

        if (health != null)
        {
            health.TakeDamage(damage);
        }
        
    }
}
