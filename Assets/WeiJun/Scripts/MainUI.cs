using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;

public class MainUI : MonoBehaviour
{
    public GameObject Log;
    public GameObject Shop;
    public GameObject Watering;
    public GameObject Fertiliser;

    public void ToggleLog()
    {
        Log.SetActive(!Log.activeSelf);
    }
    public void ToggleShop()
    {
        Shop.SetActive(!Shop.activeSelf);
    }
    public void ToggleWatering()
    {
        Watering.SetActive(!Watering.activeSelf);
    }
    public void ToggleFertiliser()
    {
        Fertiliser.SetActive(!Fertiliser.activeSelf);
    }
}
