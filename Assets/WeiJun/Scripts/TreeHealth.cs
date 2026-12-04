using UnityEngine;

public class TreeHealth : MonoBehaviour
{
    public GameObject panel;
    public TreeInspect treeInspect;

    public void DaySkip();
    {
        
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
            int totalScore = 0;

            // Soil quality
            if (treeInspect.soilQuality == "Excellent") totalScore += 3;
            else if (treeInspect.soilQuality == "Good") totalScore += 2;
            else totalScore += 1;

            // Hydration
            if (treeInspect.hydration == "High") totalScore += 3;
            else if (treeInspect.hydration == "Medium") totalScore += 2;
            else totalScore += 1;

            // Sunlight
            if (treeInspect.lightExposure == "High") totalScore += 3;
            else if (treeInspect.lightExposure == "Medium") totalScore += 2;
            else totalScore += 1;

            if (totalScore == 9)
                treeInspect.treeCondition = "Excellent";
            else if (totalScore >= 6)
                treeInspect.treeCondition = "Good";
            else
                treeInspect.treeCondition = "Bad";
        }

        Debug.Log("Tree Condition: " + treeInspect.treeCondition);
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
    public void TreeDeath()
    {
        if(treeInspect.treeHealth == 0;)
        {
            GameoverScreen.SetActive(!GameoverScreen.activeSelf);
            ResetTree();
        }

    }
    public void ResetTree();
    {
        //reset json of tree data to default
    }
}
