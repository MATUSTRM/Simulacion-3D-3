
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class PauseManager : MonoBehaviour
{
    public static event Action OnGamePaused;
    public static event Action OnGameResumed;

    [SerializeField] private UI_Manager uiManager;

    [Header("Paneles")]
    [SerializeField] private int pausePanelIndex = 1;
    [SerializeField] private int[] resumePaneles;

    [Header("Input")]
    [SerializeField] private InputActionReference pauseAction;

    private void OnEnable()
    {
        pauseAction.action.Enable();
        pauseAction.action.performed += OnPause;
    }

    private void OnDisable()
    {
        pauseAction.action.performed -= OnPause;
        pauseAction.action.Disable();
    }

    private void OnPause(InputAction.CallbackContext context)
    {
        TogglePause();
    }

    public void Pause()
    {
        GameManager.Instance.ChangeState(GameManager.GameState.Paused);

        OnGamePaused?.Invoke();

        uiManager.MostrarPanel(pausePanelIndex);
    }

    public void Resume()
    {
        GameManager.Instance.ChangeState(GameManager.GameState.Playing);

        OnGameResumed?.Invoke();

        uiManager.MostrarPaneles(resumePaneles);
    }

    public void TogglePause()
    {
        if (GameManager.Instance.CurrentState == GameManager.GameState.Paused)
            Resume();
        else
            Pause();
    }
}
