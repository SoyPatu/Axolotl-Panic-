using Dino.Utility.Audio;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class GoMenuUI : UIWindow
{
    public Button _yesButton;
    public Button _noButton;
    private void ReproducirClick()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound("Button");
        }
    }
    public void OnYesButtonClicked(int escena)
    {
        ReproducirClick();
        Time.timeScale = 1f;
        SceneManager.LoadScene(escena);
        UIManager.Instance.HideWindow("MenuUI");
    }

    public void OnNoButtonClicked()
    {
        ReproducirClick();
        Time.timeScale = 0f;

        UIManager.Instance.HideWindow("GoMenuUI");
        UIManager.Instance.ShowWindow("PauseUI");   
    }
}
