using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;
using UnityEngine.UI;
public class TreeWatering : MonoBehaviour
{
    public TreeInspect treeInspect;
    public TreeHealth treeHealth;
    public MainUI mainUI;
    public ImageTracker imageTracker;
    public TreeFertiliser treeFertiliser;
    public GameObject OverWateredEffectPrefab;
    public GameObject UnderWateredEffectPrefab;
    private GameObject CurrentTreeParticleEffect;
    public Transform TreeTransform;

    public GameObject WateringCanPrefab;
    public GameObject SprayBottlePrefab;
    public GameObject SmallSqueezeBottlePrefab;

    public GameObject CurrentWateringEquipment;
    public Vector3 WateringEquipmentPosition;
    public Quaternion WateringEquipmentRotation;
    public Transform WateringSpawnPoint;

    public GameObject SeedlingPrefab;
    public GameObject NormalSproutPrefab;
    public GameObject NormalSaplingPrefab;
    public GameObject NormalJuvenilePrefab;
    public GameObject WitheredSproutPrefab;
    public GameObject WitheredSaplingPrefab;
    public GameObject WitheredJuvenilePrefab;
    [Header("Hydration Slider")]
    public Slider HydrationSlider;
    public TMP_Text HydrationValueText;

    [Header("Hydration Slider Sections")]
    public Image UnderWateredSection;
    public Image GoodHydrationSection;
    public Image ExcellentHydrationSection;
    public Image OverWateredSection;


    private void SetSectionWidth(Image section, float start, float end)
    {
        RectTransform rect = section.GetComponent<RectTransform>();

        rect.anchorMin = new Vector2(start, 0);
        rect.anchorMax = new Vector2(end, 1);

        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
    public void UpdateHydrationSliderSections()
    {
        SetSectionWidth(UnderWateredSection, 0f, 0.25f);

        SetSectionWidth(GoodHydrationSection, 0.25f, 0.5f);

        SetSectionWidth(ExcellentHydrationSection, 0.5f, 0.75f);

        SetSectionWidth(OverWateredSection, 0.75f, 1f);
    }
    public void UpdateHydrationSlider()
    {
        switch (treeInspect.GrowthStageNO)
        {
            case 1: // Seedling
                HydrationSlider.maxValue = 90;
                break;

            case 2: // Sprout
                HydrationSlider.maxValue = 220;
                break;

            case 3: // Sapling
                HydrationSlider.maxValue = 500;
                break;

            case 4: // Juvenile
                HydrationSlider.maxValue = 850;
                break;
        }

        HydrationSlider.minValue = 0;

        HydrationSlider.value = Mathf.Clamp(
            treeInspect.HydrationValue,
            HydrationSlider.minValue,
            HydrationSlider.maxValue
        );

        HydrationValueText.text = treeInspect.HydrationValue.ToString();

        UpdateHydrationSliderSections();
    }

    public void Start()
    {
        treeInspect.ReadTree(success =>
        {
            if (!success)
            {
                Debug.LogError("Failed to load tree data for hydration slider.");
                return;
            }

            UpdateHydrationSlider();
            treeFertiliser.UpdateSoilSlider();
            mainUI.RefreshEquipmentButtons();

            Debug.Log("Hydration slider updated at start!");
        });
        
    }
    public void WaterTree()
    {
        // Preserve the selected equipment values before reading Firebase
        int selectedWateringAmount = treeInspect.WateringAmount;
        string selectedEquipment = treeInspect.EquippedItem;

        treeInspect.ReadPlayerData(success =>
        {
            if (!success)
            {
                Debug.LogError("Failed to read player data before watering!");
                return;
            }

            // Restore the selected equipment values
            treeInspect.WateringAmount = selectedWateringAmount;
            treeInspect.EquippedItem = selectedEquipment;

            treeHealth.CalculateGrowthStage();

            // Increase hydration
            treeInspect.HydrationValue += treeInspect.WateringAmount;

            // Update hydration condition
            UpdateHydration();

            treeHealth.CalculateTreeCondition();

            // Update particle effects
            TreeParticleEffects();

            // Save all four Firebase sections
            treeInspect.UpdateData(() =>
            {
                Debug.Log("Tree watering data update completed!");
                Debug.Log("Final hydration value: " + treeInspect.HydrationValue);
            });

            // Update claim button
            mainUI.UpdateClaimButton();
        });
    }
        


    public void SpawnWateringCan()
    {
        // Destroy previous equipment if it exists
        if (CurrentWateringEquipment != null)
        {
            Destroy(CurrentWateringEquipment);
        }
        treeInspect.WateringAmount = 200; // Set the watering amount for the watering can
        treeInspect.EquippedItem = "Watering Can";

        treeHealth.ButtonPress2Sound.Play();
        CurrentWateringEquipment  = Instantiate(
            WateringCanPrefab,
            WateringSpawnPoint.position,
            WateringSpawnPoint.rotation
        );

        // Save its position
        WateringEquipmentPosition = CurrentWateringEquipment.transform.position;
        WateringEquipmentRotation = CurrentWateringEquipment.transform.rotation;

        Debug.Log("Watering Can spawned.");
    }

    public void SpawnSprayBottle()
    {
        // Destroy previous equipment if it exists
        if (CurrentWateringEquipment != null)
        {
            Destroy(CurrentWateringEquipment);
        }
        treeInspect.WateringAmount = 20; // Set the watering amount for the Spay Bottle
        treeInspect.EquippedItem = "Spray Bottle";

        treeHealth.ButtonPress2Sound.Play();
        CurrentWateringEquipment  = Instantiate(
            SprayBottlePrefab,
            WateringSpawnPoint.position,
            WateringSpawnPoint.rotation
        );
        
        // Save its position
        WateringEquipmentPosition = CurrentWateringEquipment.transform.position;
        WateringEquipmentRotation = CurrentWateringEquipment.transform.rotation;

        Debug.Log("Spray Bottle spawned.");
    }

    public void SpawnSmallSqueezeBottle()
    {
        // Destroy previous equipment if it exists
        if (CurrentWateringEquipment != null)
        {
            Destroy(CurrentWateringEquipment);
        }
        treeInspect.WateringAmount = 75; // Set the watering amount for the small squeeze bottle
        treeInspect.EquippedItem = "Small Squeeze Bottle";
        
        treeHealth.ButtonPress2Sound.Play();
        CurrentWateringEquipment  = Instantiate(
            SmallSqueezeBottlePrefab,
            WateringSpawnPoint.position,
            WateringSpawnPoint.rotation
        );

        // Save its position
        WateringEquipmentPosition = CurrentWateringEquipment.transform.position;
        WateringEquipmentRotation = CurrentWateringEquipment.transform.rotation;

        Debug.Log("Small Squeeze Bottle spawned.");
    }
    public void UpdateHydration()
    {
        treeInspect.OverWatered = false;
        treeInspect.UnderWatered = false;
        if (treeInspect.GrowthStageNO == 1) // Seedling
        {
            switch (treeInspect.HydrationValue)
            {
                case >= 90:
                    treeInspect.hydration = "Poor";
                    treeInspect.OverWatered = true;
                    break;
                case >=50:
                    treeInspect.hydration = "Excellent";
                    break;
                case >=30:
                    treeInspect.hydration = "Good";
                    break;
                default:
                    treeInspect.hydration = "Poor";
                    treeInspect.UnderWatered = true;
                    break;
            }
        }
        else if (treeInspect.GrowthStageNO == 2) // Sprout
        {
            switch (treeInspect.HydrationValue)
            {
                case >= 220:
                    treeInspect.hydration = "Poor";
                    treeInspect.OverWatered = true;
                    break;
                case >=140:
                    treeInspect.hydration = "Excellent";
                    break;
                case >=100:
                    treeInspect.hydration = "Good";
                    break;
                default:
                    treeInspect.hydration = "Poor";
                    treeInspect.UnderWatered = true;
                    break;
            }
        }
        else if (treeInspect.GrowthStageNO == 3) // Sapling
        {
            switch (treeInspect.HydrationValue)
            {
                case >= 500:
                    treeInspect.hydration = "Poor";
                    treeInspect.OverWatered = true;
                    break;
                case >=350:
                    treeInspect.hydration = "Excellent";
                    break;
                case >=250:
                    treeInspect.hydration = "Good";
                    break;
                default:
                    treeInspect.hydration = "Poor";
                    treeInspect.UnderWatered = true;
                    break;
            }
        }
        else if (treeInspect.GrowthStageNO == 4) // Juvenile
        {
            switch (treeInspect.HydrationValue)
            {
                case >= 850:
                    treeInspect.hydration = "Poor";
                    treeInspect.OverWatered = true;
                    break;
                case >=550:
                    treeInspect.hydration = "Excellent";
                    break;
                case >=400:
                    treeInspect.hydration = "Good";
                    break;
                default:
                    treeInspect.hydration = "Poor";
                    treeInspect.UnderWatered = true;
                    break;
            }
        }

        UpdateHydrationSlider();

        Debug.Log("UpdateHydration Ran");
    }

    public void DehydrationDay()
    {
        treeInspect.UnderWateredMultiplier = 2;
        treeInspect.DehydrationRate = 1; // Dehydration rate per day

        switch (treeInspect.GrowthStageNO)
        {
            case 1: // Seedling
                treeInspect.DehydrationRate = 5;
                break;
            case 2: // Sprout
                treeInspect.DehydrationRate = 10;
                break;
            case 3: // Sapling
                treeInspect.DehydrationRate = 15;
                break;
            case 4: // Juvenile
                treeInspect.DehydrationRate = 20;
                break;
        }
    


        if (treeInspect.UnderWatered == true || treeInspect.OverWatered == true)
        {
            treeInspect.DehydrationRate = treeInspect.UnderWateredMultiplier * treeInspect.GrowthStageNO * treeInspect.DehydrationRate;
            treeInspect.HydrationValue -= treeInspect.DehydrationRate;
        }

        else
        {
            treeInspect.DehydrationRate = treeInspect.GrowthStageNO * treeInspect.DehydrationRate;
            treeInspect.HydrationValue -= treeInspect.DehydrationRate;
        }

        UpdateHydration(); // Update hydration after applying dehydration

        // Refresh particle effect after dehydration
        TreeParticleEffects();

        Debug.Log("DehydrationDay Ran. Dehydration Rate: " + treeInspect.DehydrationRate + " Hydration Value: " + treeInspect.HydrationValue);

    }

    //place in day skip. to show tree condition after hydration is updated.
    public void TreeParticleEffects()
    {
        // Destroy previous particle effect
        if (CurrentTreeParticleEffect != null)
        {
            Destroy(CurrentTreeParticleEffect);
        }

        if (treeInspect.OverWatered)
        {
            CurrentTreeParticleEffect = Instantiate(
                OverWateredEffectPrefab,
                TreeTransform.position,
                TreeTransform.rotation
            );

            Debug.Log("Tree is overwatered!");
        }
        else if (treeInspect.UnderWatered)
        {
            CurrentTreeParticleEffect = Instantiate(
                UnderWateredEffectPrefab,
                TreeTransform.position,
                TreeTransform.rotation
            );

            Debug.Log("Tree is underwatered!");
        }
        else
        {
            CurrentTreeParticleEffect = null;
            Debug.Log("Tree hydration is normal.");
        }

        Debug.Log("TreeParticleEffects Ran");
    }

    public GameObject GetTreePrefab()
    {
        switch (treeInspect.growthStage)
        {
            case "Seedling":
                //Debug.Log("Spawning Seedling Prefab");
                return SeedlingPrefab;

            case "Sprout":
                if (treeInspect.treeCondition == "Withering")
                {
                    //Debug.Log("Spawning Withered Sprout Prefab");
                    return WitheredSproutPrefab;
                }
                else
                {
                    //Debug.Log("Spawning Normal Sprout Prefab");
                    return NormalSproutPrefab;
                }

            case "Sapling":
                if (treeInspect.treeCondition == "Withering")
                {
                    //Debug.Log("Spawning Withered Sapling Prefab");
                    return WitheredSaplingPrefab;
                }
                else
                {
                    //Debug.Log("Spawning Normal Sapling Prefab");
                    return NormalSaplingPrefab;
                }

            case "Juvenile":
                if (treeInspect.treeCondition == "Withering")
                {
                    //Debug.Log("Spawning Withered Juvenile Prefab");
                    return WitheredJuvenilePrefab;
                }
                else
                {
                    //Debug.Log("Spawning Normal Juvenile Prefab");
                    return NormalJuvenilePrefab;
                }
            default:
                //Debug.Log("Spawning Seedling Prefab");
                return SeedlingPrefab;
        }
    }
    public void ConnectHydrationSlider(TreeWorldSpaceUI worldUI)
    {
        HydrationSlider = worldUI.HydrationSlider;
        HydrationValueText = worldUI.HydrationValueText;

        UnderWateredSection = worldUI.UnderWateredSection;
        GoodHydrationSection = worldUI.GoodHydrationSection;
        ExcellentHydrationSection = worldUI.ExcellentHydrationSection;
        OverWateredSection = worldUI.OverWateredSection;

        UpdateHydrationSlider();

        Debug.Log("Hydration slider connected!");
    }

    public void InitializeTreeUI()
    {
        if (treeInspect == null)
        {
            Debug.LogError("TreeInspect is not assigned!");
            return;
        }

        treeInspect.ReadTree(success =>
        {
            if (!success)
            {
                Debug.LogError("Failed to load tree data!");
                return;
            }

            // Update hydration slider
            if (HydrationSlider != null)
                UpdateHydrationSlider();
            else
                Debug.LogError("Hydration Slider is not connected!");

            // Update soil slider
            if (treeFertiliser != null)
                treeFertiliser.UpdateSoilSlider();

            // Refresh equipment buttons
            if (mainUI != null)
                mainUI.RefreshEquipmentButtons();

            Debug.Log("Tree UI initialized successfully!");
        });
    }


}
