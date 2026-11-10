
using UnityEngine;
using TMPro;

public class Contador : MonoBehaviour
{
    public TextMeshProUGUI textoTiempo;

    private float tiempo = 0f;
    private bool activo = false;

    public float TiempoFinal { get; private set; }
    public float TiempoActual => tiempo;

    void Start()
    {
        activo = false;
        tiempo = 0f;

        // Ocultar el cronometro al iniciar
        textoTiempo.gameObject.SetActive(false);

    }

    void Update()
    {
        if (!activo) return;

        tiempo += Time.deltaTime;

        int minutos = Mathf.FloorToInt(tiempo / 60);
        int segundos = Mathf.FloorToInt(tiempo % 60);

        textoTiempo.text = minutos.ToString("00") + ":" + segundos.ToString("00");
    }

    public void Iniciar()
    {
        // Reiniciar tiempo
        tiempo = 0f;
        TiempoFinal = 0f;

        // Mostrar cronometro
        textoTiempo.gameObject.SetActive(true);

        // Mostrar tiempo inicial
        textoTiempo.text = "00:00";

        // Activar cronometro
        activo = true;
    }

    public void Detener()
    {
        activo = false;
        TiempoFinal = tiempo;
    }
}
