
using UnityEngine;

public class PanelUI : MonoBehaviour
{
    public void Mostrar()
    {
        gameObject.SetActive(true);
    }

    public void Ocultar()
    {
        gameObject.SetActive(false);
    }
}
