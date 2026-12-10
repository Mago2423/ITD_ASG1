using UnityEngine;
using System.Collections;

public class TreeAnchor : MonoBehaviour
{
    public TreeWatering treeWatering;

    public GameObject WateringEffectPrefab;


    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("WateringEquipment"))
        {
            StartCoroutine(WateringSequence(other));
        }
    }

    IEnumerator WateringSequence(Collider other)
    {
        // Get the equipment's actual position and rotation
        treeWatering.WateringEquipmentPosition = other.transform.position;
        treeWatering.WateringEquipmentRotation = other.transform.rotation;

        // Play watering animation
        Animator animator = other.GetComponentInChildren<Animator>();

        if (animator != null)
        {
            animator.SetTrigger("Water");
        }

        // Wait for animation
        yield return new WaitForSeconds(2f);

        // Water the tree
        treeWatering.WaterTree();

        // Play watering particle effect
        WateringEffectPrefab = Instantiate(
            WateringEffectPrefab,
            treeWatering.WateringEquipmentPosition,
            treeWatering.WateringEquipmentRotation
        );

        // Destroy the watering equipment after 3 seconds
        Destroy(treeWatering.CurrentWateringEquipment, 3f);
        treeWatering.CurrentWateringEquipment = null;
        // Destroy particle effect clone after 3 seconds
        Destroy(WateringEffectPrefab, 3f);

        Debug.Log("Watering equipment detected!");
    }
}

