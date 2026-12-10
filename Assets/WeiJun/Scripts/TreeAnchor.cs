
using UnityEngine;
using System.Collections;

public class TreeAnchor : MonoBehaviour
{
    public TreeWatering treeWatering;

    public GameObject WateringEffectPrefab;

    private bool isWatering = false;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("WateringEquipment") && !isWatering)
        {
            Debug.Log("Watering equipment entered tree trigger!");
            StartCoroutine(WateringSequence(other));
        }
    }

    IEnumerator WateringSequence(Collider other)
    {
        isWatering = true;

        // Get the equipment's actual position and rotation
        treeWatering.WateringEquipmentPosition = other.transform.position;
        treeWatering.WateringEquipmentRotation = other.transform.rotation;

        // Water the tree
        treeWatering.WaterTree();

        // Spawn watering particle effect
        GameObject currentWateringEffect = Instantiate(
            WateringEffectPrefab,
            treeWatering.WateringEquipmentPosition,
            treeWatering.WateringEquipmentRotation
        );

        Destroy(currentWateringEffect, 1.5f);

        // Destroy the detected watering equipment
        GameObject equipmentToDestroy = other.transform.root.gameObject;

        Debug.Log("Destroying equipment: " + equipmentToDestroy.name);

        Destroy(equipmentToDestroy, 1.5f);

        // Clear the stored reference
        if (treeWatering.CurrentWateringEquipment == equipmentToDestroy)
        {
            treeWatering.CurrentWateringEquipment = null;
        }

        Debug.Log("Watering equipment detected!");

        yield return new WaitForSeconds(3f);

        isWatering = false;
    }
}
