using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float tiempoVida = 8f;

    private BulletPool pool;
    private float temporizador;

    public void Configurar(BulletPool bulletPool)
    {
        pool = bulletPool;
    }

    void OnEnable()
    {
        temporizador = 0f;
    }

    void Update()
    {
        temporizador += Time.deltaTime;

        if (temporizador >= tiempoVida)
        {
            DevolverAlPool();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        DevolverAlPool();
    }

    void DevolverAlPool()
    {
        if (!gameObject.activeSelf)
            return;

        pool.DevolverBala(gameObject);
    }
}