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
            Health health = target.GetComponentInChildren<Health>();

            if (!target.activeSelf || health.IsDead)
            {
                target.transform.SetPositionAndRotation(position, rotation);
                target.SetActive(true);

                health.Revive();

                return target;
            }
        }

        GameObject newTarget = Instantiate(
            targetPrefab, position, rotation, transform
        );

        targets.Add(newTarget);

        Health newHealth = newTarget.GetComponentInChildren<Health>();

        newHealth.Revive();

        return newTarget;
    }
}