
using Dino.Utility.Audio;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : UIWindow
{
    public static GameOverUI Instance { get; private set; }

    public TextMeshProUGUI resultado;
    public TextMeshProUGUI highScoreText;

    private void Awake()
    {
        Instance = this;
    }

    private void ReproducirClick()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound("Button");
        }
    }

    public void MostrarResultado(float tiempo)
    {
        Debug.Log("MostrarResultado ejecutado. Tiempo: " + tiempo);

        int minutos = Mathf.FloorToInt(tiempo / 60);
        int segundos = Mathf.FloorToInt(tiempo % 60);

        resultado.text = minutos.ToString("00") + ":" +segundos.ToString("00");

        GuardarHighScore(tiempo);
        MostrarHighScore();
    }

    public void GuardarHighScore(float tiempoActual)
    {
        float highScore = PlayerPrefs.GetFloat("HighScore", 0f);

        if (tiempoActual > highScore)
        {
            PlayerPrefs.SetFloat("HighScore", tiempoActual);
            PlayerPrefs.Save();

            Debug.Log("¡NUEVO HIGH SCORE!");
        }
    }

    public void MostrarHighScore()
    {
        float highScore = PlayerPrefs.GetFloat("HighScore", 0f);

        highScoreText.text = FormatoTiempo(highScore);
    }

    private string FormatoTiempo(float tiempo)
    {
        int minutos = Mathf.FloorToInt(tiempo / 60);
        int segundos = Mathf.FloorToInt(tiempo % 60);

        return minutos.ToString("00") + ":" +segundos.ToString("00");
    }

    public void OnTryAgainButtonClicked(int escena)
    {
        ReproducirClick();
        Time.timeScale = 1f;
       
        UIManager.Instance.HideWindow("GameOverUI");

        SceneManager.LoadScene(escena);
    }

    public void OnMenuButtonClicked(int escena)
    {
        ReproducirClick();
        Time.timeScale = 1f;
        
        UIManager.Instance.HideWindow("GameOverUI");

        SceneManager.LoadScene(escena);
    }
}
