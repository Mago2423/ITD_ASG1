using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;

public class TreeHealth : MonoBehaviour
{

    public TMP_Text EndDayTreeName;
    public TMP_Text EndDayTreeHealth;
    public TMP_Text EndDayTreeCondition;
    public TMP_Text EndDayHydration;
    public TMP_Text EndDaySoilQuality;
    public TMP_Text EndDayLightExposure;
    public TMP_Text EndDayGameDay;
    public TMP_Text EndGameScore;

    public GameObject WinScreen;
    public GameObject GameoverScreen;
    public GameObject endOfDayPanel;
    public TreeInspect treeInspect;

    public int totalScore;
    public int growthStageNO;
    bool GameOver = false;

    public void Start()
    {
        endOfDayPanel.SetActive(false);
        WinScreen.SetActive(false);
        GameoverScreen.SetActive(false);
    }


    public void DaySkip()
    {
        // Save updated health to Firebase
        UpdateTreeHealth();

        SaveTreeHealth();

        // Increase game day
        treeInspect.GameDay += 1;

        //reads firebase and updates most tree values
        treeInspect.UpdateTree();

        //update data of tree for endofdaypanel - works with update tree
        UpdateEndDayPanel();

        // Check if tree health has reached 0
        if (treeInspect.treeHealth <= 0)
        {
            TotalScoreCalculate();
            GameoverScreen.SetActive(true);
        }

        else if (treeInspect.GameDay >= 100)
        {
            //winning screen
            WinScreen.SetActive(true);
        }
        else
        {

            // Show end of day panel
            endOfDayPanel.SetActive(!endOfDayPanel.activeSelf);
        }

    }

    public void ToggleEndOfDayPanel()
    {
        //this panel includes the days data
        endOfDayPanel.SetActive(!endOfDayPanel.activeSelf);
    }

    public void CalculateTreeCondition()
    {
        if (treeInspect.soilQuality == "Bad" ||
            treeInspect.hydration == "Low" ||
            treeInspect.lightExposure == "Low")
        {
            treeInspect.treeCondition = "Withering";
        }
        else
        {
            totalScore = 0;

            // Soil quality
            if (treeInspect.soilQuality == "Excellent") 
            {
                totalScore += 3;
            }
            else if (treeInspect.soilQuality == "Good") 
            {
                totalScore += 2;
            }
            else 
            {
                totalScore += 1;
            }

            // Hydration
            if (treeInspect.hydration == "High") 
            {
                totalScore += 3;
            }
            else if (treeInspect.hydration == "Medium") 
            {
                totalScore += 2;
            }
            else 
            {
                totalScore += 1;
            }
            // Sunlight
            if (treeInspect.lightExposure == "High") 
            {
                totalScore += 3;
            }
            else if (treeInspect.lightExposure == "Medium") 
            {
                totalScore += 2;
            }
            else 
            {
                totalScore += 1;
            }

            if (totalScore == 9)
            {
                treeInspect.treeCondition = "Excellent";
            }
            else if (totalScore >= 6)
            {
                treeInspect.treeCondition = "Good";
            }
            else
            {
                treeInspect.treeCondition = "Bad";
            }
        }

        Debug.Log("Tree Condition: " + treeInspect.treeCondition);
    }

    public void CalculateGrowthStage()
    {
        growthStageNO = 0;
        if (treeInspect.growthStage == "Adult") 
            {
                growthStageNO = 3;
            }
            else if (treeInspect.growthStage == "Good") 
            {
                growthStageNO = 2;
            }
            else if (treeInspect.growthStage == "Good")
            {
                growthStageNO = 1;
            }
            else
            {
                growthStageNO = 0;
            }
    }


    public void UpdateTreeHealth()
    {
        if (treeInspect.treeCondition == "Withering")
            treeInspect.treeHealth -= 1;
        else if (treeInspect.treeCondition == "Excellent")
            treeInspect.treeHealth += 1;

        treeInspect.treeHealth = Mathf.Clamp(treeInspect.treeHealth, 0, 20);

        Debug.Log("Tree Health: " + treeInspect.treeHealth);
    }

    public void ResetTree()
    {
        //restart buton
        //reset json of tree data to default
        //send back to menu
    }

    public void UpdateEndDayPanel()
    {
        EndDayTreeName.text = "Tree: " + treeInspect.treeName;
        EndDayTreeHealth.text = "Health: " + treeInspect.treeHealth;
        EndDayTreeCondition.text = "Condition: " + treeInspect.treeCondition;
        EndDayHydration.text = "Hydration: " + treeInspect.hydration;
        EndDaySoilQuality.text = "Soil Quality: " + treeInspect.soilQuality;
        EndDayLightExposure.text = "Sunlight: " + treeInspect.lightExposure;
        EndDayGameDay.text = "Day: " + treeInspect.GameDay;
    }

    public void SaveTreeHealth()
    {
        FirebaseDatabase.DefaultInstance
            .GetReference("tree")
            .Child("treeHealth")
            .SetValueAsync(treeInspect.treeHealth);
    }
    public void TotalScoreCalculate()
    {
        int TotalScore = 0;
        TotalScore = totalScore*treeInspect.GameDay*growthStageNO;
        EndGameScore.text = $"Score: {TotalScore}";
    }
}
