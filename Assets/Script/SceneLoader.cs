
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [SerializeField] private GameObject loadingPanel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void CambiarEscena(int sceneIndex)
    {
        StartCoroutine(CargarEscena(sceneIndex));
    }

    
IEnumerator CargarEscena(int sceneIndex)
    {
        loadingPanel.SetActive(true);

        yield return null;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneIndex);

        while (!operation.isDone)
        {
            yield return null;
        }

        // Ocultar panel cuando termine la carga
        loadingPanel.SetActive(false);
    }

}
