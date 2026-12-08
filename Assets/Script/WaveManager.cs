
using UnityEngine;
using System.Collections;
using TMPro;

public class WaveManager : MonoBehaviour
{
    public TargetPool pool;
    public float transitionDelay = 0.5f;
    public Transform[] spawnPoints;

    public TMP_Text waveText;
    public Animator animator;

    public int[] targetsPerWave;
    public bool isPaused;

    public float timeBetweenWaves = 3f;

    int currentWave = 0;
    int aliveTargets;
    bool changingWave;

    void Start()
    {
        changingWave = true;
        StartCoroutine(StartNextWave());
    }

    IEnumerator StartNextWave()
    {
        changingWave = true;

        yield return new WaitForSeconds(timeBetweenWaves);
        yield return WaitWhilePaused();

        animator.SetTrigger("Close");

        yield return new WaitForSeconds(1f);
        yield return WaitWhilePaused();

        yield return new WaitForSeconds(transitionDelay);
        yield return WaitWhilePaused();

        SpawnTargets();

        yield return new WaitForSeconds(1f);
        yield return WaitWhilePaused();

        changingWave = false;

        Debug.Log("Oleada activa: " + currentWave);
    }

    IEnumerator WaitWhilePaused()
    {
        while (isPaused)
        {
            yield return null;
        }
    }

    // Animation Event: final de Close
    public void SpawnTargets()
    {
        currentWave++;

        int index = currentWave - 1;

        int amount = targetsPerWave[
            Mathf.Min(index, targetsPerWave.Length - 1)
        ];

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

            Health health = target.GetComponentInChildren<Health>(true);

            health.OnDeath -= TargetKilled;
            health.OnDeath += TargetKilled;
        }

        animator.SetTrigger("Open");
    }

    // Animation Event: final de Open

    void TargetKilled(Health target)
    {
        target.OnDeath -= TargetKilled;

        aliveTargets--;

        Debug.Log("Objetivos restantes: " + aliveTargets);

        if (aliveTargets <= 0 && !changingWave)
        {
            changingWave = true;
            StartCoroutine(StartNextWave());
        }
    }

    public void PauseWaveManager()
    {
        isPaused = true;
    }

    public void ResumeWaveManager()
    {
        isPaused = false;
    }
}
