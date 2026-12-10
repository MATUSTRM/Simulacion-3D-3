
using UnityEngine;
using System.Collections.Generic;

public class TargetPool : MonoBehaviour
{
    public GameObject targetPrefab;
    public int poolSize = 20;

    private List<GameObject> targets = new List<GameObject>();

    void Start()
    {
        for (int i = 0; i < poolSize; i++)
        {
            GameObject target = Instantiate(targetPrefab, transform);

            target.SetActive(true);

            targets.Add(target);
        }
    }

    public GameObject GetTarget(Vector3 position, Quaternion rotation)
    {
        foreach (GameObject target in targets)
        {
            Health[] healths =
                target.GetComponentsInChildren<Health>(true);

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

            if (dead)
            {
                Debug.Log("REUTILIZANDO: " + target.name);

                target.transform.SetPositionAndRotation(
                    position, rotation
                );

                foreach (Health health in healths)
                {
                    health.Revive();
                }

                return target;
            }
        }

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
