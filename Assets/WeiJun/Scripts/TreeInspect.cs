using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;

public class TreeInspect : MonoBehaviour
{
    public GameObject panel;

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

    public void Start()
    {
        ReadTree();
    }
    
    public void TogglePanel()
    {
        UpdateTree();
        panel.SetActive(!panel.activeSelf);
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

    public void CreateTree()
    {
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
            .SetRawJsonValueAsync(json);
    }

    public void ReadTree()
    {
        FirebaseDatabase.DefaultInstance
            .GetReference("tree")
            .GetValueAsync().ContinueWithOnMainThread(task =>
            {
                if (task.IsFaulted)
                {
                    Debug.LogError(task.Exception);
                }
                else if (task.IsCompleted)
                {
                    DataSnapshot snapshot = task.Result;

                    var json = snapshot.GetRawJsonValue();

                    Tree tree = JsonUtility.FromJson<Tree>(json);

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
                }
            });
    }
    public void UpdateTree()
    {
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
                }
                else
                {
                    Debug.Log("Tree updated successfully!");
                    ReadTree();
                }
            });
    }
}
