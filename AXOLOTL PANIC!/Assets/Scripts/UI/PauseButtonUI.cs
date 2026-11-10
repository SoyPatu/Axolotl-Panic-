
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PauseButtonUI : UIWindow
{
    public Button _pauseButton;

    public TextMeshProUGUI cronometro;

    private Contador contador;

    void Start()
    {
        // Obtener el contador real
        if (BulletSpawner.Instance != null)
        {
            contador = BulletSpawner.Instance.contador;
        }
        else
        {
            Debug.LogError("No se encontro BulletSpawner.");
        }
    }

    void Update()
    {
        if (contador == null) return;

        // Mostrar el mismo tiempo que utiliza GameOver
        float tiempo = contador.TiempoFinal;

        // Si sigue jugando, obtener el tiempo actual
        // Para ello utilizaremos una propiedad del Contador.
        tiempo = contador.TiempoActual;

        int minutos = Mathf.FloorToInt(tiempo / 60);
        int segundos = Mathf.FloorToInt(tiempo % 60);

        cronometro.text = string.Format("{0:00}:{1:00}", minutos, segundos);
    }

    public void Pausa()
    {
        Time.timeScale = 0f;

        UIManager.Instance.ShowWindow("PauseUI");
        UIManager.Instance.HideWindow("PauseButtonUI");
    }
}
