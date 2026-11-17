using UnityEngine;
using TMPro;

public class ControlHUD : MonoBehaviour
{
    public TMP_Text vidasTxt;
    public TMP_Text powerupTxt;
    public TMP_Text tiempoTxt;

    private void Awake()
    {
        if (vidasTxt == null || powerupTxt == null || tiempoTxt == null) Debug.LogError("Asigna los textos TMP del HUD al componente ControlHUD");
    }

    public void SetVidas(int cantidad)
    {
        if (vidasTxt != null)
        {
            vidasTxt.text = "Hearts: " + cantidad;
        }
    }

    public void SetPowerup(int cantidad)
    {
        if (powerupTxt != null)
        {
            powerupTxt.text = "Collect: " + cantidad;
        }
    }

    public void SetTime(int segundosRestantes)
    {
        if (tiempoTxt == null) return;

        int minutos = segundosRestantes / 60;
        int segundos = segundosRestantes % 60;

        tiempoTxt.text = minutos.ToString("00")+":"+segundos.ToString("00");
        
    }

}
