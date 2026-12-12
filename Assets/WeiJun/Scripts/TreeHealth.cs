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

    public TMP_Text GameOverTreeName;
    public TMP_Text GameOverTreeHealth;
    public TMP_Text GameOverGameDay;
    public TMP_Text GameOverScore;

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
        // Read latest Firebase data
        treeInspect.ReadTree(success =>
        {
            if (!success)
            {
                Debug.LogError("Failed to read tree!");
                return;
            }

            // Increase game day
            treeInspect.GameDay += 1;

            // Update growth stage and condition
            TreeGrowthStageCalculate();
            CalculateTreeCondition();

            // Update health once
            UpdateTreeHealth();

            // Determine game outcome before saving
            if (treeInspect.treeHealth <= 0)
            {
                treeInspect.GameOver = true;
                treeInspect.Win = false;
                TotalScoreCalculate();
            }
            else if (treeInspect.growthStage == "Juvenile" &&
                    treeInspect.GameDay > 20)
            {
                treeInspect.Win = true;
                treeInspect.GameOver = false;
            }
            else
            {
                treeInspect.Win = false;
                treeInspect.GameOver = false;
            }

            // Save hiddenInfo and tree data
            treeInspect.UpdateData(() =>
            {
                if (treeInspect.GameOver)
                {
                    UpdateGameOverPanel();
                    GameoverScreen.SetActive(true);
                    Debug.Log("Toggle GameoverPanel");
                }
                else if (treeInspect.Win)
                {
                    WinScreen.SetActive(true);
                    Debug.Log("Toggle WinPanel");
                }
                else
                {
                    endOfDayPanel.SetActive(true);
                    UpdateEndDayPanel();
                    mainUI.ToggleNavBar();
                    Debug.Log("Toggle EndofDayPanel");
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
        TreeGrowthStageCalculate();
        mainUI.ToggleNavBar();
        // Save the dehydration changes
        // Save hidden info first
        treeInspect.UpdateHiddenInfo(() =>
        {
            Debug.Log("Hidden info saved!");

            // Save tree data after hidden info finishes
            treeInspect.UpdateTree(() =>
            {
                Debug.Log("Tree data saved!");
                Debug.Log("Dehydration successfully saved to Firebase.");
            });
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

    public void UpdateGameOverPanel()
    {
        GameOverTreeName.text = "Tree: " + treeInspect.treeName;
        GameOverTreeHealth.text = "Health: " + treeInspect.treeHealth;
        GameOverGameDay.text = "Day: " + treeInspect.GameDay;
        GameOverScore.text = "Score: " + treeInspect.Score;
    }
    public void TotalScoreCalculate()
    {
        CalculateTreeCondition();
        CalculateGrowthStage();
        treeInspect.Score = totalScore*treeInspect.GameDay*treeInspect.GrowthStageNO;
        GameOverScore.text = $"Score: {treeInspect.Score}";
    }
    public void TreeGrowthStageCalculate()
    {
        switch (treeInspect.GameDay)
        {
            case <= 5:
                treeInspect.growthStage = "Seedling";
                break;
            case <= 10:
                treeInspect.growthStage = "Sprout";
                break;
            case <= 15:
                treeInspect.growthStage = "Sapling";
                break;
            case <= 20:
                treeInspect.growthStage = "Juvenile";
                break;
            default:
                Debug.Log("Growth stage is more than juvenile, past day 20");
                break;
        }
    }
}
