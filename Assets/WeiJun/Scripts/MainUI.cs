using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;

public class MainUI : MonoBehaviour
{
    public GameObject NavBar;
    public GameObject Log;
    public GameObject Shop;
    public GameObject Watering;
    public GameObject Fertiliser;

    public void Start()
    {
        NavBar.SetActive(true);
        Log.SetActive(false);
        Shop.SetActive(false);
        Watering.SetActive(false);
        Fertiliser.SetActive(false);
    }

    public void ToggleNavBar()
    {
        NavBar.SetActive(!NavBar.activeSelf);
        Debug.Log("Toggle NavBar");
    }
    public void ToggleLog()
    {
        Log.SetActive(!Log.activeSelf);
        ToggleNavBar();
    }
    public void ToggleShop()
    {
        Shop.SetActive(!Shop.activeSelf);
        ToggleNavBar();
    }
    public void ToggleWatering()
    {
        Watering.SetActive(!Watering.activeSelf);
        ToggleNavBar();
    }
    public void ToggleFertiliser()
    {
        Fertiliser.SetActive(!Fertiliser.activeSelf);
        ToggleNavBar();
    }
}
