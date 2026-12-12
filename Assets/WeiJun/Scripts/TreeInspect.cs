using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;
using System;

public class TreeInspect : MonoBehaviour
{
    public GameObject panel;

    //Tree Inspect Panel TMP_Text references
    public TMP_Text treeNameText;
    public TMP_Text treeHealthText;
    public TMP_Text growthStageText;
    public TMP_Text treeConditionText;
    public TMP_Text hydrationText;
    public TMP_Text soilQualityText;
    public TMP_Text lightExposureText;
    public TMP_Text informationText;
    public TMP_Text recommendedFertiliserText;
    public TMP_Text waterFrequencyText;
    public TMP_Text timeSinceLastWateringText;
    public TMP_Text timeUntilNextStageText;

    //Tree data variables
    public string treeName;
    public int treeHealth;
    public string growthStage;
    public string treeCondition;
    public string hydration;
    public string soilQuality;
    public string lightExposure;
    public string information;
    public string recommendedFertiliser;
    public string waterFrequency;
    public string timeSinceLastWatering;
    public string timeUntilNextStage;
    public int GameDay;

    //Hidden info variables
    public int GrowthStageNO;
    public int HydrationValue;
    public int DehydrationRate;
    public string EquippedItem;
    public bool OverWatered;
    public bool UnderWatered;
    public int UnderWateredMultiplier;
    public int WateringAmount;
    public bool GameOver;
    public bool Win;
    public int Score;
    public int Coins;
    public bool WateringCanBought;
    public bool SprayBottleBought;
    public bool taskDone;

    //fertiliser info variables
    public bool OverFertilised;
    public bool UnderFertilised;
    public int FertiliserAmount;
    public string FertiliserEquippedItem;
    public int FertiliseValue;
    public int UnderFertilisedMultiplier;
    public int SoilDeteriorationRate;
    

    public TreeHealth treeHealthScript;
    public ImageTracker imageTracker;

    public void Start()
    {
        //turn off tree inspect panel at start
        panel.SetActive(false);
        ReadTree();
    }
    
    public void TogglePanel()
    {
        ReadTree(success =>
        {
            if (!success)
                return;

            panel.SetActive(!panel.activeSelf);
        });
    }

    public void UpdateData(Action onComplete)
    {
        UpdateHiddenInfo(() =>
        {
            UpdateHydrationInfo(() =>
            {
                UpdateSoilQualityInfo(() =>
                {
                    UpdateTree(() =>
                    {
                        Debug.Log("All Firebase updates completed!");
                        Debug.Log("Update Data Ran");

                        onComplete?.Invoke();
                    });
                });
            });
        });
    }



    [System.Serializable]
    public class HydrationInfo
    {
        public int HydrationValue;
        public int DehydrationRate;
        public string EquippedItem;
        public bool OverWatered;
        public bool UnderWatered;
        public int UnderWateredMultiplier;
        public int WateringAmount;
    }

    public void UpdateValueHydrationInfo(HydrationInfo hydrationInfo)
    {
        hydrationInfo.HydrationValue = HydrationValue;
        hydrationInfo.DehydrationRate = DehydrationRate;
        hydrationInfo.EquippedItem = EquippedItem;
        hydrationInfo.OverWatered = OverWatered;
        hydrationInfo.UnderWatered = UnderWatered;
        hydrationInfo.UnderWateredMultiplier = UnderWateredMultiplier;
        hydrationInfo.WateringAmount = WateringAmount;
    }

    public void UpdateHydrationInfo(Action onComplete)
    {
        //Change Growth Stage to number for calculation
        treeHealthScript.CalculateGrowthStage();
        var hydrationInfo = new HydrationInfo();
        hydrationInfo.HydrationValue = HydrationValue;
        hydrationInfo.DehydrationRate = DehydrationRate;
        hydrationInfo.EquippedItem = EquippedItem;
        hydrationInfo.OverWatered = OverWatered;
        hydrationInfo.UnderWatered = UnderWatered;
        hydrationInfo.UnderWateredMultiplier = UnderWateredMultiplier;
        hydrationInfo.WateringAmount = WateringAmount;

        var json = JsonUtility.ToJson(hydrationInfo);

        FirebaseDatabase.DefaultInstance
            .GetReference("hydrationInfo")
            .SetRawJsonValueAsync(json)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);
                    return;
                }
                if (task.IsCanceled)
                {
                    Debug.LogError("hydration Info update was cancelled!");
                    return;
                }
                else
                {
                    UpdateValueHydrationInfo(hydrationInfo);
                    Debug.Log("Soil Quality info updated successfully!");

                    Debug.Log("Soil Quality Info Info Ran");

                    onComplete?.Invoke();
                }
            });
    }


    [System.Serializable]
    public class SoilQualityInfo
    {
        public bool OverFertilised;
        public bool UnderFertilised;
        public int FertiliserAmount;
        public string FertiliserEquippedItem;
        public int FertiliseValue;
        public int UnderFertilisedMultiplier;
        public int SoilDeteriorationRate;
    }
    

    public void UpdateValueSoilQualityInfo(SoilQualityInfo soilQualityInfo)
    {
        OverFertilised = soilQualityInfo.OverFertilised;
        UnderFertilised = soilQualityInfo.UnderFertilised;
        FertiliserAmount = soilQualityInfo.FertiliserAmount;
        FertiliserEquippedItem = soilQualityInfo.FertiliserEquippedItem;
        FertiliseValue = soilQualityInfo.FertiliseValue;
        UnderFertilisedMultiplier = soilQualityInfo.UnderFertilisedMultiplier;
        SoilDeteriorationRate = soilQualityInfo.SoilDeteriorationRate;
        Debug.Log("UpdateValueHiddenInfo Ran");
    }

    public void UpdateSoilQualityInfo(Action onComplete)
    {
        //Change Growth Stage to number for calculation
        treeHealthScript.CalculateGrowthStage();

        var soilQualityInfo = new SoilQualityInfo();
        soilQualityInfo.OverFertilised = OverFertilised;
        soilQualityInfo.UnderFertilised = UnderFertilised;
        soilQualityInfo.FertiliserAmount = FertiliserAmount;
        soilQualityInfo.FertiliserEquippedItem = FertiliserEquippedItem;
        soilQualityInfo.FertiliseValue = FertiliseValue;
        soilQualityInfo.UnderFertilisedMultiplier = UnderFertilisedMultiplier;
        soilQualityInfo.SoilDeteriorationRate = SoilDeteriorationRate;
        var json = JsonUtility.ToJson(soilQualityInfo);

        FirebaseDatabase.DefaultInstance
            .GetReference("SoilQualityInfo")
            .SetRawJsonValueAsync(json)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);
                    return;
                }
                if (task.IsCanceled)
                {
                    Debug.LogError("Soil Quality Info update was cancelled!");
                    return;
                }
                else
                {
                    UpdateValueSoilQualityInfo(soilQualityInfo);
                    Debug.Log("Soil Quality info updated successfully!");

                    Debug.Log("Soil Quality Info Info Ran");

                    onComplete?.Invoke();
                }
            });
    }

    [System.Serializable]
    public class HiddenInfo
    {
        public int GrowthStageNO;
        public bool GameOver;
        public bool Win;
        public int Score;
        public int Coins;
        public bool WateringCanBought;
        public bool SprayBottleBought;
        public bool taskDone;
    }

    public void UpdateValueHiddenInfo(HiddenInfo hiddenInfo)
    {
        GrowthStageNO = hiddenInfo.GrowthStageNO;

        Debug.Log("UpdateValueHiddenInfo Ran");
    }

    public void UpdateHiddenInfo(Action onComplete)
    {
        //Change Growth Stage to number for calculation
        treeHealthScript.CalculateGrowthStage();

        var hiddenInfo = new HiddenInfo();
        hiddenInfo.GrowthStageNO = GrowthStageNO;
        hiddenInfo.GameOver = GameOver;
        hiddenInfo.Win = Win;
        hiddenInfo.Score = Score;
        hiddenInfo.Coins = Coins;
        hiddenInfo.WateringCanBought = WateringCanBought;
        hiddenInfo.SprayBottleBought = SprayBottleBought;
        hiddenInfo.taskDone = taskDone;
        var json = JsonUtility.ToJson(hiddenInfo);

        FirebaseDatabase.DefaultInstance
            .GetReference("hiddenInfo")
            .SetRawJsonValueAsync(json)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);
                    return;
                }
                if (task.IsCanceled)
                {
                    Debug.LogError("Hidden info update was cancelled!");
                    return;
                }
                else
                {
                    UpdateValueHiddenInfo(hiddenInfo);
                    Debug.Log("Hidden info updated successfully!");

                    Debug.Log("Update Hidden Info Ran");

                    onComplete?.Invoke();
                }
            });
    }
    

    [System.Serializable]
    public class Tree
    {
        public string treeName;
        public int treeHealth;
        public string growthStage;
        public string treeCondition;
        public string hydration;
        public string soilQuality;
        public string lightExposure;
        public string information;
        public string recommendedFertiliser;
        public string waterFrequency;
        public string timeSinceLastWatering;
        public string timeUntilNextStage;
        public int GameDay;
    }

    public void UpdateValues(Tree tree)
    {
        treeHealth = tree.treeHealth;
        growthStage = tree.growthStage;
        treeName = tree.treeName;
        treeCondition = tree.treeCondition;
        hydration = tree.hydration;
        soilQuality = tree.soilQuality;
        lightExposure = tree.lightExposure;
        information = tree.information;
        recommendedFertiliser = tree.recommendedFertiliser;
        waterFrequency = tree.waterFrequency;
        timeSinceLastWatering = tree.timeSinceLastWatering;
        timeUntilNextStage = tree.timeUntilNextStage;
        GameDay = tree.GameDay;

        Debug.Log("Tree values Ran");
    }

    public void ReadTree(Action<bool> onComplete = null)
    {
        FirebaseDatabase.DefaultInstance
            .GetReference("tree")
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);
                    onComplete?.Invoke(false);
                    return;
                }

                if (task.IsCanceled)
                {
                    Debug.LogError("Tree read was cancelled.");
                    onComplete?.Invoke(false);
                    return;
                }

                DataSnapshot snapshot = task.Result;

                if (snapshot == null || !snapshot.Exists)
                {
                    Debug.LogError("Tree data does not exist at Firebase path 'tree'.");
                    onComplete?.Invoke(false);
                    return;
                }

                string json = snapshot.GetRawJsonValue();

                Tree tree = JsonUtility.FromJson<Tree>(json);

                UpdateValues(tree);

                if (treeNameText == null || treeHealthText == null || growthStageText == null ||
                    treeConditionText == null || hydrationText == null || soilQualityText == null ||
                    lightExposureText == null || informationText == null ||
                    recommendedFertiliserText == null || waterFrequencyText == null ||
                    timeSinceLastWateringText == null || timeUntilNextStageText == null)
                {
                    Debug.LogError("One or more TreeInspect TMP_Text references are not assigned.", this);
                    onComplete?.Invoke(false);
                    return;
                }

                treeNameText.text = $"Tree Name: {tree.treeName}";
                treeHealthText.text = $"Tree Health: {tree.treeHealth}";
                growthStageText.text = $"Growth Stage: {tree.growthStage}";
                treeConditionText.text = $"Tree Condition: {tree.treeCondition}";
                hydrationText.text = $"Hydration: {tree.hydration}";
                soilQualityText.text = $"Soil Quality: {tree.soilQuality}";
                lightExposureText.text = $"Light Exposure: {tree.lightExposure}";
                informationText.text = $"Information: {tree.information}";
                recommendedFertiliserText.text = $"Recommended Fertiliser: {tree.recommendedFertiliser}";
                waterFrequencyText.text = $"Water Frequency: {tree.waterFrequency}";
                timeSinceLastWateringText.text = $"Time Since Last Watering: {tree.timeSinceLastWatering}";
                timeUntilNextStageText.text = $"Time Until Next Stage: {tree.timeUntilNextStage}";

            

                Debug.Log("Read Tree Ran");

                onComplete?.Invoke(true);
            });
    }

    public void UpdateTree(Action onComplete)
    {
        // Check tree condition for update tree health
        treeHealthScript.CalculateTreeCondition();
        
        var tree = new Tree();

        tree.treeName = treeName;
        tree.treeHealth = treeHealth;
        tree.growthStage = growthStage;
        tree.treeCondition = treeCondition;
        tree.hydration = hydration;
        tree.soilQuality = soilQuality;
        tree.lightExposure = lightExposure;
        tree.information = information;
        tree.recommendedFertiliser = recommendedFertiliser;
        tree.waterFrequency = waterFrequency;
        tree.timeSinceLastWatering = timeSinceLastWatering;
        tree.timeUntilNextStage = timeUntilNextStage;
        tree.GameDay = GameDay;
        var json = JsonUtility.ToJson(tree);

        FirebaseDatabase.DefaultInstance
            .GetReference("tree")
            .SetRawJsonValueAsync(json)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);
                    return;
                }
                if (task.IsCanceled)
                {
                    Debug.LogError("Tree update was cancelled!");
                    return;
                }
                else
                {
                    Debug.Log("Tree updated successfully!");
                    //update data of tree for endofdaypanel - works with update tree
                    treeHealthScript.UpdateEndDayPanel();

                    imageTracker.RefreshTreePrefabs();

                    Debug.Log("Update Tree Ran");

                    onComplete?.Invoke();
                }
            });
    }


    public void SetDefaultTreeValues()
    {
        // Reset tree values
        treeName = "My Tree";
        treeHealth = 20;
        growthStage = "Seedling";
        treeCondition = "Excellent";
        hydration = "High";
        soilQuality = "Good";
        lightExposure = "High";
        information = "A healthy young tree.";
        recommendedFertiliser = "Compost";
        waterFrequency = "Every 2 days";
        timeSinceLastWatering = "Just watered";
        timeUntilNextStage = "7 days";
        GameDay = 0;

        // Reset hidden info values
        GrowthStageNO = 1;
        HydrationValue = 50;
        DehydrationRate = 1;
        EquippedItem = "";
        OverWatered = false;
        UnderWatered = false;
        UnderWateredMultiplier = 1;
        WateringAmount = 0;
        GameOver = false;
        Win = false;
        Score = 0;

        Debug.Log("Tree reset to default values!");
    }

}