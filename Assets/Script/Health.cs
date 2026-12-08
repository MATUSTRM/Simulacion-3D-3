using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    public float maxHp = 100f;
    public float hp;

    [Header("Sonido de muerte")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private float volume = 1f;

    Renderer[] renderers;
    Collider[] colliders;

    public bool IsDead { get; private set; }

    public event Action<Health> OnDeath;

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        colliders = GetComponentsInChildren<Collider>(true);
        hp = maxHp;
    }

    public void TakeDamage(float damage)
    {
        if (IsDead) return;

        hp -= damage;

        Debug.Log(name + " Vida: " + hp);

        if (hp <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        IsDead = true;
        Debug.Log("MUERTO: " + IsDead +
          " | ID: " + GetInstanceID());
        Debug.Log("MURIÓ: " + name);
        Debug.Log("Objeto raíz: " + transform.root.name);
        Debug.Log("Raíz activa: " + transform.root.gameObject.activeSelf);

        if (deathSound != null)
            AudioSource.PlayClipAtPoint(deathSound, transform.position, volume);

        foreach (Renderer r in renderers)
            r.enabled = false;

        foreach (Collider c in colliders)
            c.enabled = false;

        OnDeath?.Invoke(this);

        TargetScore targetScore = GetComponent<TargetScore>();

        if (targetScore != null)
            targetScore.GiveScore();
    }
    [ContextMenu("Revive")]
    public void Revive()
    {
        Debug.Log("REVIVE: " + GetInstanceID());
        hp = maxHp;
        IsDead = false;

        foreach (Renderer r in renderers)
            r.enabled = true;

        foreach (Collider c in colliders)
            c.enabled = true;
    }
}