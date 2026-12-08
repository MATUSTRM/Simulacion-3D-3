
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text scoreText;
    public TMP_Text comboText;

    public float comboTime = 3f;
    public int maxCombo = 10;

    int score;
    public int Score => score;
    int combo;

    float comboTimer;

    void OnEnable()
    {
        TargetScore.OnTargetScore += AddScore;
    }

    void OnDisable()
    {
        TargetScore.OnTargetScore -= AddScore;
    }

    void Update()
    {
        if (combo > 0)
        {
            comboTimer -= Time.deltaTime;

            if (comboTimer <= 0)
            {
                ResetCombo();
            }
        }
    }

    void AddScore(int points)
    {
        combo++;

        combo = Mathf.Min(combo, maxCombo);

        comboTimer = comboTime;

        int finalPoints = points * combo;

        score += finalPoints;

        UpdateUI();

        Debug.Log("Combo x" + combo + " | +" + finalPoints);
    }

    void ResetCombo()
    {
        combo = 0;

        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = score.ToString();

        if (comboText != null)
            comboText.text = "COMBO x" + combo;
    }
}
