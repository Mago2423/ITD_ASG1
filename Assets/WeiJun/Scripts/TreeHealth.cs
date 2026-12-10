using UnityEngine;
using TMPro;
using Firebase.Auth;
using Firebase.Extensions;
using Firebase.Database;
using UnityEngine.SceneManagement;
using System;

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
    public TreeWatering treeWatering;
    public MainUI mainUI;

    public int totalScore;
    public int growthStageNO;

    public void Start()
    {
        endOfDayPanel.SetActive(false);
        WinScreen.SetActive(false);
        GameoverScreen.SetActive(false);
    }

    
    public void DaySkip()
    {
        //read
        treeInspect.ReadTree(success =>
        {
            if (!success)
                return;

            // Increase game day
            treeInspect.GameDay += 1;

            // Update hidden info and tree data
            treeInspect.UpdateData(() =>
            {
                // Check health after updating
                if (treeInspect.treeHealth <= 0)
                {
                    TotalScoreCalculate();
                    GameoverScreen.SetActive(true);
                    treeInspect.GameOver = true;
                    Debug.Log("Toggle GameoverPanel");
                }
                else if (treeInspect.GameDay >= 100)
                {
                    WinScreen.SetActive(true);
                    treeInspect.Win = true;
                    Debug.Log("Toggle WinPanel");
                }
                else
                {
                    endOfDayPanel.SetActive(true);
                    Debug.Log("Toggle EndofDayPanel");
                    mainUI.ToggleNavBar();
                }


                Debug.Log("DaySkip Ran");
            });
        });
    }

    public void CloseEndOfDayPanel()
    {
        //this panel includes the days data
        endOfDayPanel.SetActive(!endOfDayPanel.activeSelf);
        // Apply dehydration AFTER showing the panel
        treeWatering.DehydrationDay();
        mainUI.ToggleNavBar();

        // Save the dehydration changes
        treeInspect.UpdateData(() =>
        {
            Debug.Log("Dehydration updated and saved.");
        });
    }

    public void BackToMenu()
    {
        //this panel includes the days data
        ResetTree();
        SceneManager.LoadScene("MenuScene");
    }

    public void CalculateTreeCondition()
    {
        totalScore = 0;
        if (treeInspect.soilQuality == "Poor" ||
            treeInspect.hydration == "Poor" ||
            treeInspect.lightExposure == "Poor")
        {
            treeInspect.treeCondition = "Withering";
        }
        else
        {

            // Soil quality
            switch (treeInspect.soilQuality)
            {
                case "Excellent":
                    totalScore += 3;
                    break;
                case "Good":
                    totalScore += 2;
                    break;
                default:
                    totalScore += 1;
                    break;
            }

            // Hydration
            switch (treeInspect.hydration)
            {
                case "Excellent":
                    totalScore += 3;
                    break;
                case "Good":
                    totalScore += 2;
                    break;
                default:
                    totalScore += 1;
                    break;
            }
            // Sunlight
            switch (treeInspect.lightExposure)
            {
                case "Excellent":
                    totalScore += 3;
                    break;
                case "Good":
                    totalScore += 2;
                    break;
                default:
                    totalScore += 1;
                    break;
            }

            switch (totalScore)
            {
                case >= 8:
                    treeInspect.treeCondition = "Excellent";
                    break;
                case >= 4:
                    treeInspect.treeCondition = "Good";
                    break;
                default:
                    treeInspect.treeCondition = "Bad";
                    break;
            }
        }

        Debug.Log("Tree Condition: " + treeInspect.treeCondition);
    }

    public void CalculateGrowthStage()
    {
        if (treeInspect.growthStage == "Juvenile") 
            {
                treeInspect.GrowthStageNO = 4;
            }
            else if (treeInspect.growthStage == "Sapling") 
            {
                treeInspect.GrowthStageNO = 3;
            }
            else if (treeInspect.growthStage == "Sprout")
            {
                treeInspect.GrowthStageNO = 2;
            }
            else
            {
                treeInspect.GrowthStageNO = 1;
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
        treeInspect.SetDefaultTreeValues();

        treeInspect.UpdateTree(() =>
        {
            Debug.Log("Tree reset successfully!");

            // Return to menu after saving
            SceneManager.LoadScene("MenuScene");
        });

        Debug.Log("ResetTree Ran");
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

        Debug.Log("UpdateEndDayPanel Ran");
    }
    public void TotalScoreCalculate()
    {
        int TotalScore = 0;
        CalculateGrowthStage();
        TotalScore = totalScore*treeInspect.GameDay*treeInspect.GrowthStageNO;
        EndGameScore.text = $"Score: {TotalScore}";
    }
}
