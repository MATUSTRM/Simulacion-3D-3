
using UnityEngine;
using TMPro;

public class Cronometro : MonoBehaviour
{
    public float tiempo;
    public TMP_Text textoTiempo;

    void Update()
    {
        tiempo += Time.deltaTime;

        textoTiempo.text = "Tiempo: " + tiempo.ToString("F0") + " s";
    }

    public void Reiniciar()
    {
        tiempo = 0;
    }

    public void Detener()
    {
        enabled = false;
    }

    public void Continuar()
    {
        enabled = true;
    }
}
