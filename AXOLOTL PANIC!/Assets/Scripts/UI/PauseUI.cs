using DG.Tweening;
using Dino.Utility.Audio;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class PauseUI : UIWindow
{
    private void ReproducirClick()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound("Button");
        }
    }
    public void Reanudar()
    {
        ReproducirClick();
        UIManager.Instance.HideWindow("PauseUI");
        Time.timeScale = 0f;

        // Buscar el BulletSpawner de la escena Game
        if (BulletSpawner.Instance != null)
        {
            BulletSpawner.Instance.ReanudarConCuentaRegresiva();
        }
        else
        {
            Debug.LogError("No se encontro el BulletSpawner en la escena Game.");
            Time.timeScale = 1f;
        }
    }

    public void OnQuitButtonClicked()
    {
        ReproducirClick();
        Time.timeScale = 0f;

        Debug.Log("Quit button clicked");

        UIManager.Instance.HideWindow("PauseUI");
        UIManager.Instance.ShowWindow("GoMenuUI");
    }
}
