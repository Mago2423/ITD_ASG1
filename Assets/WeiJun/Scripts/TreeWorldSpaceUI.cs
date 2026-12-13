using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TreeWorldSpaceUI : MonoBehaviour
{
    [Header("Soil Slider")]
    public Slider SoilSlider;
    public TMP_Text SoilValueText;

    public Image UnderFertilisedSection;
    public Image GoodSection;
    public Image ExcellentSection;
    public Image OverFertilisedSection;

    [Header("Hydration Slider")]
    public Slider HydrationSlider;
    public TMP_Text HydrationValueText;

    public Image UnderWateredSection;
    public Image GoodHydrationSection;
    public Image ExcellentHydrationSection;
    public Image OverWateredSection;

    [Header("Equipment Buttons")]
    public Button WateringCanSpawnButton;
    public Button SprayBottleSpawnButton;
    
}