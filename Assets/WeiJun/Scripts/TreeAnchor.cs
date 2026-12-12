
using UnityEngine;
using System.Collections;

public class TreeAnchor : MonoBehaviour
{
    public TreeWatering treeWatering;
    public TreeHealth treeHealth;
    public TreeFertiliser treeFertiliser;

    public GameObject WateringEffectPrefab;
    public GameObject FertiliserEffectPrefab;

    private bool isInteracting = false;

    public void OnTriggerEnter(Collider other)
    {
        if (isInteracting)
            return;

        if (other.CompareTag("WateringEquipment"))
        {
            StartCoroutine(WateringSequence(other));
        }
        else if (other.CompareTag("FeritilisingEquipment"))
        {
            StartCoroutine(FertilisingSequence(other));
        }
    }

    IEnumerator WateringSequence(Collider other)
    {
        isInteracting = true;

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

        isInteracting = false;
    }

    IEnumerator FertilisingSequence(Collider other)
    {
        isInteracting = true;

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

        isInteracting = false;
    }
}
