using UnityEngine;

public class PauseObject : MonoBehaviour
{
    Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        GameManager.Instance.OnGameStateChanged += ChangeState;
    }

    private void OnDisable()
    {
        GameManager.Instance.OnGameStateChanged -= ChangeState;
    }

    private void ChangeState(GameManager.GameState state)
    {
        if (rb == null) return;

        rb.isKinematic = state != GameManager.GameState.Playing;
    }
}