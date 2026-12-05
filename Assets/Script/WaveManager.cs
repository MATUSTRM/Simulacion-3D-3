
using UnityEngine;
using System.Collections;
using TMPro;

public class WaveManager : MonoBehaviour
{
    public TargetPool pool;
    public Transform[] spawnPoints;

    public TMP_Text waveText;

    public int currentWave = 0;
    public int initialTargets = 5;
    public int targetsPerWave = 3;

    public float timeBetweenWaves = 3f;

    int aliveTargets;
    bool changingWave;

    void Start()
    {
        StartCoroutine(StartNextWave());
    }

    IEnumerator StartNextWave()
    {
        changingWave = true;

        yield return new WaitForSeconds(timeBetweenWaves);

        currentWave++;

        int amount = initialTargets + 
                     (currentWave - 1) * targetsPerWave;

        aliveTargets = amount;

        if (waveText != null)
            waveText.text = "OLEADA " + currentWave;

        Debug.Log("Comienza oleada " + currentWave);

        for (int i = 0; i < amount; i++)
        {
            Transform point = spawnPoints[
                Random.Range(0, spawnPoints.Length)
            ];

            GameObject target = pool.GetTarget(
                point.position,
                point.rotation
            );

            Health health = target.GetComponent<Health>();

            health.OnDeath += TargetKilled;
        }

        changingWave = false;
    }

    void TargetKilled(Health target)
    {
        target.OnDeath -= TargetKilled;

        aliveTargets--;

        Debug.Log("Objetivos restantes: " + aliveTargets);

        if (aliveTargets <= 0 && !changingWave)
        {
            StartCoroutine(StartNextWave());
        }
    }
}
