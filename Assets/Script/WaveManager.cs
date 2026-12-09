
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using TMPro;

public class WaveManager : MonoBehaviour
{
    [Header("Referencias")]
    public TargetPool pool;
    public TMP_Text waveText;
    public Animator animator;

    [Header("Oleadas")]
    public WaveConfig[] waves;

    [Header("Transiciones")]
    public float transitionDelay = 0.5f;
    public float timeBetweenWaves = 3f;

    public bool isPaused;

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

        yield return WaitForTime(timeBetweenWaves);

        animator.SetTrigger("Close");

        yield return WaitForTime(1f);
        yield return WaitForTime(transitionDelay);

        SpawnTargets();

        yield return WaitForTime(1f);

        changingWave = false;

        Debug.Log("Oleada activa: " + currentWave);
    }

    IEnumerator WaitWhilePaused()
    {
        while (isPaused)
            yield return null;
    }

    IEnumerator WaitForTime(float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            yield return WaitWhilePaused();

            timer += Time.deltaTime;

            yield return null;
        }
    }

    // Animation Event: final de Close
    public void SpawnTargets()
    {
        if (currentWave >= waves.Length)
        {
            Debug.Log("Todas las oleadas completadas");
            currentWave = 0;
        }

        WaveConfig wave = waves[currentWave];

        currentWave++;

        aliveTargets = wave.targetAmount;

        if (waveText != null)
            waveText.text = "OLEADA " + currentWave;

        Debug.Log("Comienza oleada: " + wave.waveName);

        StartCoroutine(SpawnWaveTargets(wave));

        animator.SetTrigger("Open");
    }

    IEnumerator SpawnWaveTargets(WaveConfig wave)
    {
        List<SpawnPoint> availablePoints = new List<SpawnPoint>();

        for (int i = 0; i < wave.targetAmount; i++)
        {
            yield return WaitWhilePaused();

            availablePoints.Clear();

            // Buscar SpawnPoints libres
            foreach (SpawnPoint point in wave.spawnPoints)
            {
                if (point.currentTarget == null ||
                    !point.currentTarget.activeInHierarchy)
                {
                    availablePoints.Add(point);
                }
            }

            // Esperar hasta encontrar una posición libre
            while (availablePoints.Count == 0)
            {
                yield return WaitWhilePaused();
                yield return null;

                foreach (SpawnPoint point in wave.spawnPoints)
                {
                    if (point.currentTarget == null ||
                        !point.currentTarget.activeInHierarchy)
                    {
                        availablePoints.Add(point);
                    }
                }
            }

            int index = wave.randomSpawn
                ? Random.Range(0, availablePoints.Count)
                : 0;

            SpawnPoint selectedPoint = availablePoints[index];

            GameObject target = selectedPoint.currentTarget;

            // Obtener un objetivo nuevo o reutilizar el anterior
            if (target == null)
            {
                target = pool.GetTarget(
                    selectedPoint.transform.position,
                    selectedPoint.transform.rotation
                );

                selectedPoint.currentTarget = target;
            }
            else
            {
                target.transform.SetPositionAndRotation(
                    selectedPoint.transform.position,
                    selectedPoint.transform.rotation
                );

                target.SetActive(true);
            }

            Health health = target.GetComponentInChildren<Health>(true);

            health.OnDeath -= TargetKilled;
            health.OnDeath += TargetKilled;

            if (i < wave.targetAmount - 1)
                yield return WaitForTime(wave.spawnInterval);
        }
    }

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
