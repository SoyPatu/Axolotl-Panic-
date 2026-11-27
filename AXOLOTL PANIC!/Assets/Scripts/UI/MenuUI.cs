using Dino.Utility.Audio;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUI : UIWindow
{

    private void ReproducirClick()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound("Button");
        }
    }

    public void OnMenuButtonClicked(int escena)
    {
        ReproducirClick();
        SceneManager.LoadScene(escena);
        UIManager.Instance.HideWindow("MenuUI");
    }

    public void OnSettingsButtonClicked()
    {
        ReproducirClick();
        Debug.Log("Settings button clicked");

        UIManager.Instance.ShowWindow("SettingsUI");

    }

    public void OnCreditsButtonClicked()
    {
        ReproducirClick();
        Debug.Log("Credits button clicked");

        UIManager.Instance.ShowWindow("CreditsUI");

    }

}
