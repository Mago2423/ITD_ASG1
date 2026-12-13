using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;
using UnityEngine.UI;



public class TreeFertiliser : MonoBehaviour
{
    
    public TreeInspect treeInspect;
    public TreeHealth treeHealth;
    public MainUI mainUI;
    public ImageTracker imageTracker;
    public GameObject OverFertilisedEffectPrefab;
    public GameObject UnderFertilisedEffectPrefab;
    private GameObject CurrentTreeFertiliserParticleEffect;
    public Transform TreeTransform;

    public GameObject FertiliserBigPrefab;
    public GameObject FertiliserMediumPrefab;
    public GameObject FertiliserSmallPrefab;

    public GameObject CurrentFertiliserEquipment;
    public Vector3 FertiliserEquipmentPosition;
    public Quaternion FertiliserEquipmentRotation;
    public Transform FertiliserSpawnPoint;

    [Header("Soil Quality Slider")]
    public Slider SoilSlider;
    public TMP_Text SoilValueText;

    [Header("Soil Slider Sections")]
    public Image UnderFertilisedSection;
    public Image GoodSection;
    public Image ExcellentSection;
    public Image OverFertilisedSection;


    
    public void UpdateSoilSlider()
    {
        switch (treeInspect.GrowthStageNO)
        {
            case 1: // Seedling
                SoilSlider.maxValue = 90 * 1.2f;
                break;

            case 2: // Sprout
                SoilSlider.maxValue = 220 * 1.2f;
                break;

            case 3: // Sapling
                SoilSlider.maxValue = 500 * 1.2f;
                break;

            case 4: // Juvenile
                SoilSlider.maxValue = 850 * 1.2f;
                break;

            default:
                return;
        }

        SoilSlider.minValue = 0;

        SoilSlider.value = Mathf.Clamp(
            treeInspect.FertiliseValue,
            SoilSlider.minValue,
            SoilSlider.maxValue
        );

        SoilValueText.text = treeInspect.FertiliseValue.ToString();

        UpdateSoilSliderSections();
    }


    public void UpdateSoilSliderSections()
    {
        float goodThreshold = 0;
        float excellentThreshold = 0;
        float overFertilisedThreshold = 0;

        switch (treeInspect.GrowthStageNO)
        {
            case 1: // Seedling
                goodThreshold = 30;
                excellentThreshold = 50;
                overFertilisedThreshold = 90;
                break;

            case 2: // Sprout
                goodThreshold = 100;
                excellentThreshold = 140;
                overFertilisedThreshold = 220;
                break;

            case 3: // Sapling
                goodThreshold = 250;
                excellentThreshold = 350;
                overFertilisedThreshold = 500;
                break;

            case 4: // Juvenile
                goodThreshold = 400;
                excellentThreshold = 550;
                overFertilisedThreshold = 850;
                break;

            default:
                return;
        }

        float total = overFertilisedThreshold * 1.2f;

        SetSectionWidth(UnderFertilisedSection, 0f, goodThreshold / total);

        SetSectionWidth(GoodSection,
            goodThreshold / total,
            excellentThreshold / total);

        SetSectionWidth(ExcellentSection,
        excellentThreshold / total,
        overFertilisedThreshold / total);

        SetSectionWidth(OverFertilisedSection,
        overFertilisedThreshold / total,
        1f);
    }

    private void SetSectionWidth(Image section, float start, float end)
    {
        RectTransform rect = section.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(start, 0);
        rect.anchorMax = new Vector2(end, 1);

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public void FertiliseTree()
    {
        // Preserve the selected fertiliser before reading Firebase.
        int selectedFertiliserAmount = treeInspect.FertiliserAmount;
        string selectedFertiliserItem = treeInspect.FertiliserEquippedItem;

        treeInspect.ReadTree(success =>
        {
            if (!success)
                return;

            // Restore the selected fertiliser after reading Firebase.
            treeInspect.FertiliserAmount = selectedFertiliserAmount;
            treeInspect.FertiliserEquippedItem = selectedFertiliserItem;

            treeHealth.CalculateGrowthStage();

            // Apply fertiliser.
            treeInspect.FertiliseValue += treeInspect.FertiliserAmount;

            // Update soil condition.
            UpdateSoilQuality();
            treeHealth.CalculateTreeCondition();

            // Spawn particle effects.
            TreeFertiliserParticleEffects();

            // Save updated data to Firebase.
            treeInspect.UpdateData(() =>
            {
                Debug.Log("Tree Soil Quality data update completed!");
                Debug.Log("Fertiliser Amount: " + treeInspect.FertiliserAmount);
                Debug.Log("Fertiliser Item: " + treeInspect.FertiliserEquippedItem);
                Debug.Log("Final Fertilise Value: " + treeInspect.FertiliseValue);

                mainUI.UpdateClaimButton();
            });
        });
    }
    


    public void SpawnFertiliserBig()
    {
        // Destroy previous equipment if it exists
        if (CurrentFertiliserEquipment != null)
        {
            Destroy(CurrentFertiliserEquipment);
        }
        treeInspect.FertiliserAmount = 200; // Set the Fertiliser Amount for the watering can
        treeInspect.FertiliserEquippedItem = "FertiliserBig";

        treeHealth.ButtonPress2Sound.Play();
        CurrentFertiliserEquipment  = Instantiate(
            FertiliserBigPrefab,
            FertiliserSpawnPoint.position,
            FertiliserSpawnPoint.rotation
        );

        // Save its position
        FertiliserEquipmentPosition = CurrentFertiliserEquipment.transform.position;
        FertiliserEquipmentRotation = CurrentFertiliserEquipment.transform.rotation;

        Debug.Log("Watering Can spawned.");
    }

    public void SpawnFertiliserMedium()
    {
        // Destroy previous equipment if it exists
        if (CurrentFertiliserEquipment != null)
        {
            Destroy(CurrentFertiliserEquipment);
        }
        treeInspect.FertiliserAmount = 75; // Set the watering amount for the Spay Bottle
        treeInspect.FertiliserEquippedItem = "FertiliserMedium";

        treeHealth.ButtonPress2Sound.Play();
        CurrentFertiliserEquipment  = Instantiate(
            FertiliserMediumPrefab,
            FertiliserSpawnPoint.position,
            FertiliserSpawnPoint.rotation
        );
        
        // Save its position
        FertiliserEquipmentPosition = CurrentFertiliserEquipment.transform.position;
        FertiliserEquipmentRotation = CurrentFertiliserEquipment.transform.rotation;

        Debug.Log("Spray Bottle spawned.");
    }

    public void SpawnFertiliserSmall()
    {
        // Destroy previous equipment if it exists
        if (CurrentFertiliserEquipment != null)
        {
            Destroy(CurrentFertiliserEquipment);
        }
        treeInspect.FertiliserAmount = 20; // Set the watering amount for the small squeeze bottle
        treeInspect.FertiliserEquippedItem = "FertiliserSmall";
        
        treeHealth.ButtonPress2Sound.Play();
        CurrentFertiliserEquipment  = Instantiate(
            FertiliserSmallPrefab,
            FertiliserSpawnPoint.position,
            FertiliserSpawnPoint.rotation
        );

        // Save its position
        FertiliserEquipmentPosition = CurrentFertiliserEquipment.transform.position;
        FertiliserEquipmentRotation = CurrentFertiliserEquipment.transform.rotation;

        Debug.Log("Small Squeeze Bottle spawned.");
    }
    public void UpdateSoilQuality()
    {
        treeInspect.OverFertilised = false;
        treeInspect.UnderFertilised = false;
        if (treeInspect.GrowthStageNO == 1) // Seedling
        {
            switch (treeInspect.FertiliseValue)
            {
                case >= 90:
                    treeInspect.soilQuality = "Poor";
                    treeInspect.OverFertilised = true;
                    break;
                case >=50:
                    treeInspect.soilQuality = "Excellent";
                    break;
                case >=30:
                    treeInspect.soilQuality = "Good";
                    break;
                default:
                    treeInspect.soilQuality = "Poor";
                    treeInspect.UnderFertilised = true;
                    break;
            }
        }
        else if (treeInspect.GrowthStageNO == 2) // Sprout
        {
            switch (treeInspect.FertiliseValue)
            {
                case >= 220:
                    treeInspect.soilQuality = "Poor";
                    treeInspect.OverFertilised = true;
                    break;
                case >=140:
                    treeInspect.soilQuality = "Excellent";
                    break;
                case >=100:
                    treeInspect.soilQuality = "Good";
                    break;
                default:
                    treeInspect.soilQuality = "Poor";
                    treeInspect.UnderFertilised = true;
                    break;
            }
        }
        else if (treeInspect.GrowthStageNO == 3) // Sapling
        {
            switch (treeInspect.FertiliseValue)
            {
                case >= 500:
                    treeInspect.soilQuality = "Poor";
                    treeInspect.OverFertilised = true;
                    break;
                case >=350:
                    treeInspect.soilQuality = "Excellent";
                    break;
                case >=250:
                    treeInspect.soilQuality = "Good";
                    break;
                default:
                    treeInspect.soilQuality = "Poor";
                    treeInspect.UnderFertilised = true;
                    break;
            }
        }
        else if (treeInspect.GrowthStageNO == 4) // Juvenile
        {
            switch (treeInspect.FertiliseValue)
            {
                case >= 850:
                    treeInspect.soilQuality = "Poor";
                    treeInspect.OverFertilised = true;
                    break;
                case >=550:
                    treeInspect.soilQuality = "Excellent";
                    break;
                case >=400:
                    treeInspect.soilQuality = "Good";
                    break;
                default:
                    treeInspect.soilQuality = "Poor";
                    treeInspect.UnderFertilised = true;
                    break;
            }
        }

        UpdateSoilSlider();

        Debug.Log("UpdateSoilQuality Ran");
    }

    public void SoilDeteriorationDay()
    {
        treeInspect.UnderFertilisedMultiplier = 2;
        treeInspect.SoilDeteriorationRate = 1; // Soil Deterioration Rate per day

        switch (treeInspect.GrowthStageNO)
        {
            case 1: // Seedling
                treeInspect.SoilDeteriorationRate = 5;
                break;
            case 2: // Sprout
                treeInspect.SoilDeteriorationRate = 10;
                break;
            case 3: // Sapling
                treeInspect.SoilDeteriorationRate = 15;
                break;
            case 4: // Juvenile
                treeInspect.SoilDeteriorationRate = 20;
                break;
        }
    


        if (treeInspect.UnderFertilised == true || treeInspect.OverFertilised == true)
        {
            treeInspect.SoilDeteriorationRate = treeInspect.UnderFertilisedMultiplier * treeInspect.GrowthStageNO * treeInspect.SoilDeteriorationRate;
            treeInspect.FertiliseValue -= treeInspect.SoilDeteriorationRate;
        }

        else
        {
            treeInspect.SoilDeteriorationRate = treeInspect.GrowthStageNO * treeInspect.SoilDeteriorationRate;
            treeInspect.FertiliseValue -= treeInspect.SoilDeteriorationRate;
        }

        UpdateSoilQuality(); // Update Soil Quility after applying Soil Deterioration

        // Refresh particle effect after Soil Deterioration
        TreeFertiliserParticleEffects();

        Debug.Log("SoilDeteriorationDay Ran. Soil Deterioration Rate: "
        + treeInspect.SoilDeteriorationRate
        + " Fertilise Value: "
        + treeInspect.FertiliseValue);

    }

    //place in day skip. to show tree condition after Soil Quility is updated.
    public void TreeFertiliserParticleEffects()
    {
        // Destroy previous particle effect
        if (CurrentTreeFertiliserParticleEffect != null)
        {
            Destroy(CurrentTreeFertiliserParticleEffect);
        }

        if (treeInspect.OverFertilised)
        {
            CurrentTreeFertiliserParticleEffect = Instantiate(
                OverFertilisedEffectPrefab,
                TreeTransform.position,
                TreeTransform.rotation
            );

            Debug.Log("Tree is overFertilised!");
        }
        else if (treeInspect.UnderFertilised)
        {
            CurrentTreeFertiliserParticleEffect = Instantiate(
                UnderFertilisedEffectPrefab,
                TreeTransform.position,
                TreeTransform.rotation
            );

            Debug.Log("Tree is underFertilised!");
        }
        else
        {
            CurrentTreeFertiliserParticleEffect = null;
            Debug.Log("Tree Soil Quility is normal.");
        }

        Debug.Log("TreeParticleEffects Ran");
    }
}

