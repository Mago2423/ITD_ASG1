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
    public Transform TreeFertiliserTransform;

    public GameObject FertiliserBigPrefab;
    public GameObject FertiliserMediumPrefab;
    public GameObject FertiliserSmallPrefab;

    public GameObject CurrentFertiliserEquipment;
    public Vector3 FertiliserEquipmentPosition;
    public Quaternion FertiliserEquipmentRotation;
    public Transform FertiliserSpawnPoint;




    public void FertiliseTree()
    {
        treeInspect.ReadTree(success =>
        {
            if (!success)
                return;

            treeHealth.CalculateGrowthStage();

            // Update fertilise value
            treeInspect.FertiliseValue += treeInspect.FertiliserAmount;

            // Check Soil condition
            UpdateSoilQuality();
            treeHealth.CalculateTreeCondition();

            // Spawn particle effects
            TreeFertiliserParticleEffects();

            // Save updated data to Firebase
            treeInspect.UpdateData(() =>
            {
                Debug.Log("Tree Soil Quility data update completed!");
                Debug.Log("Final Fertilise value: " + treeInspect.FertiliseValue);
            });

            // Update claim button
            mainUI.UpdateClaimButton();
        });
    }
    


    public void SpawnWateringCan()
    {
        // Destroy previous equipment if it exists
        if (CurrentFertiliserEquipment != null)
        {
            Destroy(CurrentFertiliserEquipment);
        }
        treeInspect.FertiliserAmount = 50; // Set the Fertiliser Amount for the watering can
        treeInspect.EquippedItem = "FertiliserBig";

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

    public void SpawnSprayBottle()
    {
        // Destroy previous equipment if it exists
        if (CurrentFertiliserEquipment != null)
        {
            Destroy(CurrentFertiliserEquipment);
        }
        treeInspect.FertiliserAmount = 30; // Set the watering amount for the Spay Bottle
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

    public void SpawnSmallSqueezeBottle()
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
                TreeFertiliserTransform.position,
                TreeFertiliserTransform.rotation
            );

            Debug.Log("Tree is overFertilised!");
        }
        else if (treeInspect.UnderFertilised)
        {
            CurrentTreeFertiliserParticleEffect = Instantiate(
                UnderFertilisedEffectPrefab,
                TreeFertiliserTransform.position,
                TreeFertiliserTransform.rotation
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

