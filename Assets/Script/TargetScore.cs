
using UnityEngine;
using System;

public class TargetScore : MonoBehaviour
{
    public int points = 100;

    public static event Action<int> OnTargetScore;

    public void GiveScore()
    {
        OnTargetScore?.Invoke(points);
    }
}
