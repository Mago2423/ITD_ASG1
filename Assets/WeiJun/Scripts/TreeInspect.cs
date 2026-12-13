using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;
using System;

public class TreeInspect : MonoBehaviour
{
    public enum PlayerDataReadStatus
    {
        Loaded,
        NotFound,
        Failed
    }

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
        panel.SetActive(false);

        ReadPlayerDataWithStatus(status =>
        {
            if (status == PlayerDataReadStatus.Loaded)
            {
                Debug.Log("Existing player data loaded!");
                RefreshLoadedTreeState();
            }
            else if (status == PlayerDataReadStatus.NotFound)
            {
                Debug.Log("No player data found. Creating default data...");

                SetDefaultTreeValues();

                UpdateData(() =>
                {
                    Debug.Log("New player data created successfully!");
                    RefreshLoadedTreeState();
                });
            }
            else
            {
                Debug.LogError("Player data could not be loaded. Existing data was not replaced.");
            }
        });
    }

    private void RefreshLoadedTreeState()
    {
        UpdateTreeUI();
        treeHealthScript.mainUI.UpdateClaimButton();
        treeHealthScript.mainUI.RefreshEquipmentButtons();
        imageTracker.RefreshTreePrefabs();
        treeHealthScript.treeWatering.TreeParticleEffects();
        treeHealthScript.treeFertiliser.UpdateSoilSlider();
        treeHealthScript.treeWatering.UpdateHydrationSlider();
        Debug.Log("Tree state and sliders refreshed from loaded data.");
    }

    public DatabaseReference GetPlayerReference()
    {
        if (FirebaseAuth.DefaultInstance.CurrentUser == null)
        {
            Debug.LogError("No user is logged in!");
            return null;
        }

        string uid = FirebaseAuth.DefaultInstance.CurrentUser.UserId;

        return FirebaseDatabase.DefaultInstance
            .GetReference("players")
            .Child(uid);
    }

    public void ReadPlayerData(Action<bool> onComplete = null)
    {
        ReadPlayerDataWithStatus(status =>
            onComplete?.Invoke(status == PlayerDataReadStatus.Loaded));
    }

    public void ReadPlayerDataWithStatus(Action<PlayerDataReadStatus> onComplete)
    {
        DatabaseReference playerRef = GetPlayerReference();

        if (playerRef == null)
        {
            onComplete?.Invoke(PlayerDataReadStatus.Failed);
            return;
        }

        playerRef.GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError(task.Exception);
                onComplete?.Invoke(PlayerDataReadStatus.Failed);
                return;
            }

            if (task.IsCanceled)
            {
                Debug.LogError("Player data read cancelled!");
                onComplete?.Invoke(PlayerDataReadStatus.Failed);
                return;
            }

            DataSnapshot snapshot = task.Result;

            if (snapshot == null)
            {
                Debug.LogError("Player data read returned no snapshot.");
                onComplete?.Invoke(PlayerDataReadStatus.Failed);
                return;
            }

            if (!snapshot.Exists)
            {
                onComplete?.Invoke(PlayerDataReadStatus.NotFound);
                return;
            }

            bool hasAnyGameData =
                snapshot.Child("tree").Exists ||
                snapshot.Child("hiddenInfo").Exists ||
                snapshot.Child("hydrationInfo").Exists ||
                snapshot.Child("SoilQualityInfo").Exists;

            if (!hasAnyGameData)
            {
                onComplete?.Invoke(PlayerDataReadStatus.NotFound);
                return;
            }

            // Get all four sections
            string treeJson = snapshot.Child("tree").GetRawJsonValue();
            string hiddenJson = snapshot.Child("hiddenInfo").GetRawJsonValue();
            string hydrationJson = snapshot.Child("hydrationInfo").GetRawJsonValue();
            string soilJson = snapshot.Child("SoilQualityInfo").GetRawJsonValue();

            // Check that all sections exist
            if (string.IsNullOrEmpty(treeJson) ||
                string.IsNullOrEmpty(hiddenJson) ||
                string.IsNullOrEmpty(hydrationJson) ||
                string.IsNullOrEmpty(soilJson))
            {
                Debug.LogError("Some player data sections are missing!");
                onComplete?.Invoke(PlayerDataReadStatus.Failed);
                return;
            }

            // Convert JSON into C# objects
            Tree tree = JsonUtility.FromJson<Tree>(treeJson);
            HiddenInfo hiddenInfo = JsonUtility.FromJson<HiddenInfo>(hiddenJson);
            HydrationInfo hydrationInfo = JsonUtility.FromJson<HydrationInfo>(hydrationJson);
            SoilQualityInfo soilInfo = JsonUtility.FromJson<SoilQualityInfo>(soilJson);

            // Copy Firebase data into local variables
            UpdateValues(tree);
            UpdateValueHiddenInfo(hiddenInfo);
            UpdateValueHydrationInfo(hydrationInfo);
            UpdateValueSoilQualityInfo(soilInfo);

            // Update Tree Inspect UI
            UpdateTreeUI();

            Debug.Log("All player data loaded successfully!");

            onComplete?.Invoke(PlayerDataReadStatus.Loaded);
        });
    }

    public void UpdateTreeUI()
    {
        treeNameText.text = $"Tree Name: {treeName}";
        treeHealthText.text = $"Tree Health: {treeHealth}";
        growthStageText.text = $"Growth Stage: {growthStage}";
        treeConditionText.text = $"Tree Condition: {treeCondition}";
        hydrationText.text = $"Hydration: {hydration}";
        soilQualityText.text = $"Soil Quality: {soilQuality}";
        lightExposureText.text = $"Light Exposure: {lightExposure}";
        informationText.text = $"Information: {information}";
        recommendedFertiliserText.text = $"Recommended Fertiliser: {recommendedFertiliser}";
        waterFrequencyText.text = $"Water Frequency: {waterFrequency}";
        timeSinceLastWateringText.text = $"Time Since Last Watering: {timeSinceLastWatering}";
        timeUntilNextStageText.text = $"Time Until Next Stage: {timeUntilNextStage}";
    }
    
    
    public void TogglePanel()
    {
        UpdateTreeUI();
        panel.SetActive(!panel.activeSelf);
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
        HydrationValue = hydrationInfo.HydrationValue;
        DehydrationRate = hydrationInfo.DehydrationRate;
        EquippedItem = hydrationInfo.EquippedItem;
        OverWatered = hydrationInfo.OverWatered;
        UnderWatered = hydrationInfo.UnderWatered;
        UnderWateredMultiplier = hydrationInfo.UnderWateredMultiplier;
        WateringAmount = hydrationInfo.WateringAmount;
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

        DatabaseReference playerRef = GetPlayerReference();

        if (playerRef == null)
            return;
        GetPlayerReference();
            playerRef.Child("hydrationInfo")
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
                    Debug.Log("hydration info updated successfully!");

                    Debug.Log("hydration Info Info Ran");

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
        Debug.Log("UpdateValueSoilQualityInfo Ran");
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

        DatabaseReference playerRef = GetPlayerReference();

        if (playerRef == null)
            return;

        GetPlayerReference();
            playerRef.Child("SoilQualityInfo")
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
        GameOver = hiddenInfo.GameOver;
        Win = hiddenInfo.Win;
        Score = hiddenInfo.Score;
        Coins = hiddenInfo.Coins;
        WateringCanBought = hiddenInfo.WateringCanBought;
        SprayBottleBought = hiddenInfo.SprayBottleBought;
        taskDone = hiddenInfo.taskDone;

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

        DatabaseReference playerRef = GetPlayerReference();

        if (playerRef == null)
            return;

        GetPlayerReference();
            playerRef.Child("hiddenInfo")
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
        ReadPlayerData(success =>
        {
            onComplete?.Invoke(success);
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

        DatabaseReference playerRef = GetPlayerReference();

        if (playerRef == null)
            return;

        GetPlayerReference();
            playerRef.Child("tree")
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
        // Tree values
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

        // Hidden info
        GrowthStageNO = 1;
        GameOver = false;
        Win = false;
        Score = 0;
        Coins = 0;
        WateringCanBought = false;
        SprayBottleBought = false;
        taskDone = false;

        // Hydration info
        HydrationValue = 50;
        DehydrationRate = 1;
        EquippedItem = "";
        OverWatered = false;
        UnderWatered = false;
        UnderWateredMultiplier = 1;
        WateringAmount = 0;

        // Soil quality info
        OverFertilised = false;
        UnderFertilised = false;
        FertiliserAmount = 0;
        FertiliserEquippedItem = "";
        FertiliseValue = 50;
        UnderFertilisedMultiplier = 1;
        SoilDeteriorationRate = 1;

        Debug.Log("Default player data assigned!");
    }

}