
using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartScene : MonoBehaviour
{
    public void ReiniciarEscena()
    {
        int escenaActual = SceneManager.GetActiveScene().buildIndex;

        SceneLoader.Instance.CambiarEscena(escenaActual);
    }
}
