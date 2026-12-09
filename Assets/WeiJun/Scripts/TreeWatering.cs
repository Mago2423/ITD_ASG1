using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;
public class TreeWatering : MonoBehaviour
{
    public TreeInspect treeInspect;
    public TreeHealth treeHealth;
    bool OverWatered = false;
    bool UnderWatered = false;
    int UnderWateredMultiplier = 1;
    int WateringAmount = 20;

    public void WaterTree()
    {
        treeInspect.ReadTree(success =>
        {
            if (!success)
                return;

            WateringEquipment();

            //check what hydration the tree has after watering
            UpdateHydration();

            //Update Particle effects based on hydration
            TreeParticleEffects();

            // Update the tree data in Firebase
            treeInspect.UpdateData(() =>
            {
                Debug.Log("Tree watered successfully.");
                // The UI of the Watering and hydration conditions here
            });
        });
    }

    public void WateringEquipment()
    {

        //iniciate the watering equipment ontop of the tree and have particle effects before hiding or destroying object


        // Check if the player has the watering can equipped
        if (treeInspect.EquippedItem == "Watering Can")
        {
            WateringAmount = 20; // Set the watering amount for the watering can
        }
        else if (treeInspect.EquippedItem == "Sprinkler")
        {
            WateringAmount = 50; // Set the watering amount for the sprinkler
        }
        else
        {
            Debug.LogWarning("No valid watering equipment equipped.");
            WateringAmount = 0; // No watering if no valid equipment is equipped
        }
        // Increase hydration by WateringAmount
        treeInspect.HydrationValue += WateringAmount;

        Debug.Log("WateringEquipment Ran. Hydration Value: " + treeInspect.HydrationValue);
    }

    public void UpdateHydration()
    {

        treeInspect.HydrationValue -= treeInspect.DehydrationRate * treeInspect.GrowthStageNO;
        OverWatered = false;
        UnderWatered = false;
        if (treeInspect.GrowthStageNO == 1) // Seedling
        {
            switch (treeInspect.HydrationValue)
            {
                case >= 90:
                    treeInspect.hydration = "Poor";
                    OverWatered = true;
                    break;
                case >=50:
                    treeInspect.hydration = "Excellent";
                    break;
                case >=30:
                    treeInspect.hydration = "Good";
                    break;
                default:
                    treeInspect.hydration = "Poor";
                    UnderWatered = true;
                    break;
            }
        }
        else if (treeInspect.GrowthStageNO == 2) // Sprout
        {
            switch (treeInspect.HydrationValue)
            {
                case >= 220:
                    treeInspect.hydration = "Poor";
                    OverWatered = true;
                    break;
                case >=140:
                    treeInspect.hydration = "Excellent";
                    break;
                case >=100:
                    treeInspect.hydration = "Good";
                    break;
                default:
                    treeInspect.hydration = "Poor";
                    UnderWatered = true;
                    break;
            }
        }
        else if (treeInspect.GrowthStageNO == 3) // Sapling
        {
            switch (treeInspect.HydrationValue)
            {
                case >= 500:
                    treeInspect.hydration = "Poor";
                    OverWatered = true;
                    break;
                case >=350:
                    treeInspect.hydration = "Excellent";
                    break;
                case >=250:
                    treeInspect.hydration = "Good";
                    break;
                default:
                    treeInspect.hydration = "Poor";
                    UnderWatered = true;
                    break;
            }
        }
        else if (treeInspect.GrowthStageNO == 4) // Juvenile
        {
            switch (treeInspect.HydrationValue)
            {
                case >= 850:
                    treeInspect.hydration = "Poor";
                    OverWatered = true;
                    break;
                case >=550:
                    treeInspect.hydration = "Excellent";
                    break;
                case >=400:
                    treeInspect.hydration = "Good";
                    break;
                default:
                    treeInspect.hydration = "Poor";
                    UnderWatered = true;
                    break;
            }
        }

        Debug.Log("UpdateHydration Ran");
        //check what is the dehydration rate after watering
        DehydrationDay();
    }

    public void DehydrationDay()
    {
        UnderWateredMultiplier = 1;
        treeInspect.DehydrationRate = 0; // Dehydration rate per day

        if (UnderWatered == true || OverWatered == true)
        {
            treeInspect.DehydrationRate = UnderWateredMultiplier * treeInspect.GrowthStageNO * treeInspect.DehydrationRate;
            treeInspect.HydrationValue -= treeInspect.DehydrationRate;
        }

        else
        {
            treeInspect.DehydrationRate = treeInspect.GrowthStageNO * treeInspect.DehydrationRate;
            treeInspect.HydrationValue -= treeInspect.DehydrationRate;
        }

        Debug.Log("DehydrationDay Ran. Dehydration Rate: " + treeInspect.DehydrationRate + " Hydration Value: " + treeInspect.HydrationValue);

    }

    //place in day skip. to show tree condition after hydration is updated.
    public void TreeParticleEffects()
    {
        if (OverWatered)
        {
            // Trigger overwatering particle effect
            Debug.Log("Tree is overwatered! Triggering overwatering particle effect.");
        }
        else if (UnderWatered)
        {
            // Trigger underwatering particle effect
            Debug.Log("Tree is underwatered! Triggering underwatering particle effect.");
        }
        else
        {
            // No particle effects needed
            Debug.Log("Tree hydration is normal. No particle effects triggered.");
        }

        Debug.Log("TreeParticleEffects Ran");
    }

    
}
