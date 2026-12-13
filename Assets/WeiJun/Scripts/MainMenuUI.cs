using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    public AudioSource[] sounds;
    public Button StartButton;
    public void StartGame()
    {
        StartButton.interactable = false;
        sounds[0].Play();
        SceneManager.LoadScene("GameScene");
    }
    public void SignIn()
    {
        sounds[0].Play();
        SceneManager.LoadScene("SigninScene");
    }
    public void Website()
    {
        sounds[0].Play();
        Application.OpenURL("https://dda-x-itd-asg1.web.app/infowebsite.html?demo");
    }
}
