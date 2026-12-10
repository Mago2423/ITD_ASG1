using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    public void StartGame()
    {
        SceneManager.LoadScene("GameScene");
    }
    public void SignIn()
    {
        SceneManager.LoadScene("SigninScene");
    }
    public void Website()
    {
        Application.OpenURL("https://dda-x-itd-asg1.web.app/infowebsite.html?demo");
    }
}
