
using UnityEngine;
using TMPro;

public class GameOverPanel : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private ScoreManager scoreManager;

    private void OnEnable()
    {
        ActualizarPuntaje();
    }

    private void ActualizarPuntaje()
    {
        scoreText.text = scoreManager.Score.ToString();
    }
}
