using Dino.Utility.Audio;
using UnityEngine;
using UnityEngine.UI;

public class CreditsUI : UIWindow
{
    private void ReproducirClick()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySound("Button");
        }
    }

    public void OnReturnButtonClicked()
    {
        ReproducirClick();
        Debug.Log("Return button clicked");

        UIManager.Instance.ShowWindow("MenuUI");
    }

}
