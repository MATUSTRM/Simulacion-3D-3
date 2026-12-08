
using UnityEngine;

[System.Serializable]
public class WaveConfig
{
    [Header("Identificacion")]
    public string waveName;

    [Header("Cantidad de objetivos")]
    public int targetAmount = 5;

    [Header("Spawn Points")]
    public SpawnPoint[] spawnPoints;

    [Header("Aparicion")]
    public float spawnInterval = 0f;

    [Header("Configuracion")]
    public bool randomSpawn = true;
}
