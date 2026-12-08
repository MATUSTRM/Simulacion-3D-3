using UnityEngine;

public class UI_Manager : MonoBehaviour
{
    public PanelUI[] paneles;

    private void OnEnable()
    {
        Timer.OnTimerFinish += mostrarpanelgameover;
    }

    public void MostrarPanel(int indice)
    {
        OcultarTodos();

        if (indice >= 0 && indice < paneles.Length)
        {
            paneles[indice].Mostrar();
        }
    }

    public void MostrarPaneles(int[] indices)
    {
        OcultarTodos();

        foreach (int indice in indices)
        {
            if (indice >= 0 && indice < paneles.Length)
            {
                paneles[indice].Mostrar();
            }
        }
    }

    public void OcultarTodos()
    {
        foreach (PanelUI panel in paneles)
        {
            if (panel != null)
                panel.Ocultar();
        }
    }

    public void mostrarpanelgameover()
    {
        MostrarPanel(3);
    }
}