using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;
using UnityEngine.UI;

public class MainUI : MonoBehaviour
{
    public TreeHealth treeHealth;
    public TreeInspect treeInspect;
    public TreeWatering treeWatering;
    public GameObject NavBar;
    public GameObject Log;
    public GameObject Shop;
    public GameObject Watering;
    public GameObject Fertiliser;
    public GameObject TaskBar;
    public TMP_Text TaskText;
    public TMP_Text CoinsText;
    public Button claimButton;
    public Button BuyWateringCanButton;
    public Button BuySprayBottleButton;
    public Button WateringCanSpawnButton;
    public Button SprayBottleSpawnButton;
    public TMP_Text ErrorMessageShop;


    public void Start()
    {
        NavBar.SetActive(true);
        Log.SetActive(false);
        Shop.SetActive(false);
        Watering.SetActive(false);
        Fertiliser.SetActive(false);
        UpdateClaimButton();
        RefreshEquipmentButtons();
    }

    public void RefreshEquipmentButtons()
    {
        BuyWateringCanButton.interactable = !treeInspect.WateringCanBought;
        BuySprayBottleButton.interactable = !treeInspect.SprayBottleBought;
        WateringCanSpawnButton.interactable = treeInspect.WateringCanBought;
        SprayBottleSpawnButton.interactable = treeInspect.SprayBottleBought;
    }

    public void SpawnWateringCan()
    {
        if (treeInspect.WateringCanBought)
            treeWatering.SpawnWateringCan();
    }

    public void SpawnSprayBottle()
    {
        if (treeInspect.SprayBottleBought)
            treeWatering.SpawnSprayBottle();
    }

    public void UpdateClaimButton()
    {
        if (treeInspect.hydration == "Poor")
        {
            claimButton.interactable = false;
            TaskText.text = "Water the Tree until Hydrated (Not Done)";
        }
        else
        {
            claimButton.interactable = !treeInspect.taskDone;
            TaskText.text = "Tree is Hydrated. Claim your 5 Coins";
        }
    }

    public void PressClaimButton()
    {
        if (treeInspect.taskDone)
            return;
        else
        {
            treeHealth.ButtonPress2Sound.Play();

            treeInspect.taskDone = true;
            treeInspect.Coins += 5;

            TaskBar.SetActive(false);

            UpdateClaimButton();

            CoinsText.text = $"Coins: {treeInspect.Coins}";

            treeInspect.UpdateData(() =>
            {
                Debug.Log("Coins and task completion saved!");
            });
            Debug.Log("PressClaimButton Ran");
        }
    }
    
    public void ToggleNavBar()
    {
        NavBar.SetActive(!NavBar.activeSelf);
        Debug.Log("Toggle NavBar");
    }

    public void ToggleTaskBar()
    {
        TaskBar.SetActive(!TaskBar.activeSelf);
        UpdateClaimButton();
        Debug.Log("Toggle TaskBar");
    }

    public void ToggleLog()
    {
        TaskBar.SetActive(!TaskBar.activeSelf);
        treeHealth.ButtonPress1Sound.Play();
        treeHealth.pagesSound.Play();
        Log.SetActive(!Log.activeSelf);
        ToggleNavBar();
    }
    public void ToggleShop()
    {
        TaskBar.SetActive(!TaskBar.activeSelf);
        treeHealth.ButtonPress1Sound.Play();
        treeHealth.pagesSound.Play();
        Shop.SetActive(!Shop.activeSelf);
        ToggleNavBar();
        CoinsText.text = $"Coins: {treeInspect.Coins}";
        ErrorMessageShop.text = "";
    }

    public void BuyWateringCan()
    {
        if (treeInspect.Coins >= 10 && !treeInspect.WateringCanBought)
        {
            treeInspect.Coins -= 10;
            treeHealth.BuySound.Play();
            treeInspect.WateringCanBought = true;

            RefreshEquipmentButtons();

            treeInspect.UpdateData(() =>
            {
                Debug.Log("Watering Can purchase saved!");
            });
            CoinsText.text = $"Coins: {treeInspect.Coins}";
        }
        else if (treeInspect.Coins < 10)
        {
            ErrorMessageShop.text = "You do not have enough Coins";
        }
        Debug.Log("WateringCan Unlocked");
    }
   
    public void BuySprayBottle()
    {
        if (treeInspect.Coins >= 5 && !treeInspect.SprayBottleBought)
        {
            treeInspect.Coins -= 5;
            treeHealth.BuySound.Play();
            treeInspect.SprayBottleBought = true;

            RefreshEquipmentButtons();

            treeInspect.UpdateData(() =>
            {
                Debug.Log("Spray Bottle purchase saved!");
            });
            CoinsText.text = $"Coins: {treeInspect.Coins}";
        }
        else if (treeInspect.Coins < 5)
        {
            ErrorMessageShop.text = "You do not have enough Coins";
        }
        Debug.Log("Spray Bottle Unlocked");
    }

    public void ToggleWatering()
    {
        TaskBar.SetActive(!TaskBar.activeSelf);
        treeHealth.ButtonPress1Sound.Play();
        treeHealth.pagesSound.Play();
        Watering.SetActive(!Watering.activeSelf);
        ToggleNavBar();
    }
    public void ToggleFertiliser()
    {
        TaskBar.SetActive(!TaskBar.activeSelf);
        treeHealth.ButtonPress1Sound.Play();
        treeHealth.pagesSound.Play();
        Fertiliser.SetActive(!Fertiliser.activeSelf);
        ToggleNavBar();
    }
}
