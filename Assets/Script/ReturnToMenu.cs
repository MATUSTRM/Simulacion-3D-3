
using UnityEngine;

public class ReturnToMenu : MonoBehaviour
{
    [SerializeField] private int menuSceneIndex = 0;

    public void VolverAlMenu()
    {
        SceneLoader.Instance.CambiarEscena(menuSceneIndex);
    }
}
