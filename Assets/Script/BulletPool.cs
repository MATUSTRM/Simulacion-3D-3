using UnityEngine;
using System.Collections.Generic;

public class BulletPool : MonoBehaviour
{
    [Header("Configuracion del Pool")]
    public GameObject bulletPrefab;
    public int cantidadInicial = 10;

    private Queue<GameObject> pool =
        new Queue<GameObject>();

    void Awake()
    {
        CrearPool();
    }

    void CrearPool()
    {
        for (int i = 0; i < cantidadInicial; i++)
        {
            CrearNuevaBala();
        }
    }

    GameObject CrearNuevaBala()
    {
        GameObject bullet = Instantiate(bulletPrefab);

        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript == null)
        {
            Debug.LogError("El Prefab necesita el script Bullet.");
            Destroy(bullet);
            return null;
        }

        bulletScript.Configurar(this);

        bullet.SetActive(false);

        pool.Enqueue(bullet);

        return bullet;
    }

    public GameObject ObtenerBala(
        Vector3 posicion,
        Quaternion rotacion
    )
    {
        GameObject bullet;

        if (pool.Count > 0)
        {
            bullet = pool.Dequeue();
        }
        else
        {
            bullet = CrearNuevaBala();

            if (bullet == null)
                return null;

            pool.Dequeue();
        }

        bullet.transform.SetPositionAndRotation(
            posicion,
            rotacion
        );

        bullet.SetActive(true);

        return bullet;
    }

    public void DevolverBala(GameObject bullet)
    {
        if (bullet == null || !bullet.activeSelf)
            return;

        Rigidbody rb = bullet.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        bullet.SetActive(false);

        pool.Enqueue(bullet);
    }
}