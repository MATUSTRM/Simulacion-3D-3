
using UnityEngine;
using UnityEngine.UI;
using System;

public class Timer : MonoBehaviour
{
    public Image timerFill;
    public float startTime = 60f;

    public static event Action OnTimerStart;
    public static event Action OnTimerFinish;

    float timeRemaining;
    [SerializeField] bool isRunning;

    void Start()
    {
        timeRemaining = startTime;
        UpdateUI();
    }

    void Update()
    {
        if (!isRunning)
            return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            isRunning = false;

            UpdateUI();

            OnTimerFinish?.Invoke();

            Debug.Log("Tiempo terminado");
            return;
        }

        UpdateUI();
    }

    public void StartTimer()
    {
        if (isRunning || timeRemaining <= 0)
            return;

        isRunning = true;
        OnTimerStart?.Invoke();
    }

    public void PauseTimer()
    {
        isRunning = false;
    }

    public void StopTimer()
    {
        isRunning = false;
        timeRemaining = startTime;

        UpdateUI();
    }

    void UpdateUI()
    {
        if (timerFill != null)
            timerFill.fillAmount = timeRemaining / startTime;
    }
}
