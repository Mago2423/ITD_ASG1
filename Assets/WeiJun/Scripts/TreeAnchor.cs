
using UnityEngine;
using System.Collections;

public class TreeAnchor : MonoBehaviour
{
    public TreeWatering treeWatering;
    public TreeHealth treeHealth;
    public TreeFertiliser treeFertiliser;

    public GameObject WateringEffectPrefab;
    public GameObject FertiliserEffectPrefab;


    public void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("WateringEquipment"))
        {
            StartCoroutine(WateringSequence(other));
        }
        else if (other.CompareTag("FertilisingEquipment"))
        {
            StartCoroutine(FertilisingSequence(other));
        }
    }

    IEnumerator WateringSequence(Collider other)
    {

        treeWatering.WateringEquipmentPosition = other.transform.position;
        treeWatering.WateringEquipmentRotation = other.transform.rotation;

        treeWatering.WaterTree();
        treeHealth.WaterSplashSound.Play();

        GameObject effect = Instantiate(
            WateringEffectPrefab,
            treeWatering.WateringEquipmentPosition,
            treeWatering.WateringEquipmentRotation
        );

        Destroy(effect, 1f);

        GameObject equipmentToDestroy = other.transform.root.gameObject;

        if (treeWatering.CurrentWateringEquipment == equipmentToDestroy)
            treeWatering.CurrentWateringEquipment = null;

        Destroy(equipmentToDestroy, 1f);

        yield return new WaitForSeconds(3f);

    }

    IEnumerator FertilisingSequence(Collider other)
    {

        treeFertiliser.FertiliserEquipmentPosition = other.transform.position;
        treeFertiliser.FertiliserEquipmentRotation = other.transform.rotation;

        treeFertiliser.FertiliseTree();
        treeHealth.FertiliserSound.Play();

        GameObject effect = Instantiate(
            FertiliserEffectPrefab,
            treeFertiliser.FertiliserEquipmentPosition,
            treeFertiliser.FertiliserEquipmentRotation
        );

        Destroy(effect, 1f);

        GameObject equipmentToDestroy = other.transform.root.gameObject;

        if (treeFertiliser.CurrentFertiliserEquipment == equipmentToDestroy)
            treeFertiliser.CurrentFertiliserEquipment = null;

        Destroy(equipmentToDestroy, 1f);

        yield return new WaitForSeconds(3f);

    }
}
