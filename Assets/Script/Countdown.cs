using UnityEngine;
using TMPro;

public class Countdown : MonoBehaviour
{
    public TMP_Text countdownText;

    public int startCount = 3;

    private int currentCount;

    void Start()
    {
        currentCount = startCount;
        UpdateText();
    }

    public void ReduceCount()
    {
        if (currentCount > 0)
        {
            currentCount--;
            UpdateText();
        }
    }

    void UpdateText()
    {
        if (currentCount > 0)
        {
            countdownText.text = currentCount.ToString();
        }
        else
        {
            countdownText.text = "START!";
        }
    }
}
