
using UnityEngine;
using System.Collections.Generic;

public class TargetPool : MonoBehaviour
{
    public GameObject targetPrefab;
    public int poolSize = 20;

    List<GameObject> targets = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject target = Instantiate(targetPrefab, transform);

            target.SetActive(false);

            targets.Add(target);
        }
    }

    public GameObject GetTarget(Vector3 position, Quaternion rotation)
    {
        foreach (GameObject target in targets)
        {
            Health[] healths = target.GetComponentsInChildren<Health>(true);


            Debug.Log("REVISANDO: " + target.name);
            Debug.Log("ACTIVO: " + target.activeSelf);
            Debug.Log("HEALTH ENCONTRADOS: " + healths.Length);

            foreach (Health health in healths)
            {
                Debug.Log(
                    "VIDA: " + health.hp +
                    " | MUERTO: " + health.IsDead +
                    " | ID: " + health.GetInstanceID()
                );
            }
            if (healths.Length == 0)
                continue;

            bool dead = false;

            foreach (Health health in healths)
            {
                if (health.IsDead)
                {
                    dead = true;
                    break;
                }
            }

            // Objetivo muerto: revivirlo.
            if (dead)
            {
                Debug.Log("REVIVIENDO: " + target.name);

                target.transform.SetPositionAndRotation(position, rotation);

                foreach (Health health in healths)
                {
                    health.Revive();
                }

                target.SetActive(true);

                return target;
            }

            // Objetivo nuevo: utilizarlo por primera vez.
            if (!target.activeSelf)
            {
                Debug.Log("ACTIVANDO: " + target.name);

                target.transform.SetPositionAndRotation(position, rotation);

                target.SetActive(true);

                return target;
            }
        }

        // Si no hay objetivos disponibles, crear uno nuevo.
        Debug.Log("CREANDO NUEVO OBJETIVO");

        GameObject newTarget = Instantiate(
            targetPrefab,
            position,
            rotation,
            transform
        );

        targets.Add(newTarget);

        return newTarget;
    }
}
