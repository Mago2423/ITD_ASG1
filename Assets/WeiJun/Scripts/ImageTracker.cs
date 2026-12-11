
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTracker : MonoBehaviour
{
    public TreeWatering treeWatering;

    [SerializeField]
    private ARTrackedImageManager trackedImageManager;

    [SerializeField]
    private GameObject[] placeablePrefabs;

    // Original prefabs, identified by reference image name.
    private Dictionary<string, GameObject> prefabLookup =
        new Dictionary<string, GameObject>();

    // Separate instances for each physical tracked image.
    private Dictionary<TrackableId, GameObject> spawnedPrefabs =
        new Dictionary<TrackableId, GameObject>();
        

    private void Start()
    {
        Debug.Log("ImageTracker Start() is running!");

        if (trackedImageManager == null)
        {
            Debug.LogError("Tracked Image Manager is not assigned!");
            return;
        }

        SetupPrefabs();

        trackedImageManager.trackablesChanged.AddListener(OnImageChanged);
    }

    void SetupPrefabs()
    {
        foreach (GameObject prefab in placeablePrefabs)
        {
            if (prefab == null)
                continue;

            prefabLookup[prefab.name] = prefab;

            Debug.Log("Registered prefab: " + prefab.name);
        }
    }

    void OnImageChanged(
        ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (ARTrackedImage trackedImage in eventArgs.added)
            UpdateImage(trackedImage);

        foreach (ARTrackedImage trackedImage in eventArgs.updated)
            UpdateImage(trackedImage);

        foreach (var lostObj in eventArgs.removed)
        {
            TrackableId id = lostObj.Value.trackableId;

            if (spawnedPrefabs.TryGetValue(id, out GameObject spawnedPrefab))
            {
                Destroy(spawnedPrefab);
                spawnedPrefabs.Remove(id);
            }
        }
    }

    void UpdateImage(ARTrackedImage trackedImage)
    {
        if (trackedImage == null)
            return;

        string imageName = trackedImage.referenceImage.name;
        TrackableId id = trackedImage.trackableId;

        if (!prefabLookup.TryGetValue(imageName, out GameObject prefab))
        {
            Debug.LogError("No prefab found for: " + imageName);
            return;
        }

        // Create a separate instance for each physical image.
        if (!spawnedPrefabs.TryGetValue(id, out GameObject spawnedPrefab))
        {
            spawnedPrefab = Instantiate(prefab, trackedImage.transform);

            spawnedPrefab.name = prefab.name;

            spawnedPrefab.transform.localPosition =
                prefab.transform.localPosition;

            spawnedPrefab.transform.localRotation =
                prefab.transform.localRotation;

            spawnedPrefab.transform.localScale =
                prefab.transform.localScale;

            spawnedPrefabs.Add(id, spawnedPrefab);

            Debug.Log("Created prefab for: " + imageName);
        }

        if (trackedImage.trackingState == TrackingState.Tracking)
        {
            spawnedPrefab.SetActive(true);

            Debug.Log("Enabling associated content: " + imageName);

            // Detect the tree using its Tag.
            if (spawnedPrefab.CompareTag("Tree"))
            {
                if (treeWatering != null)
                {
                    // Assign the tree position
                    treeWatering.TreeTransform = spawnedPrefab.transform;

                    // Find TreeAnchor inside the spawned tree
                    TreeAnchor anchor =
                        spawnedPrefab.GetComponentInChildren<TreeAnchor>();

                    if (anchor != null)
                    {
                        // Connect TreeAnchor to TreeWatering
                        anchor.treeWatering = treeWatering;

                        Debug.Log("TreeAnchor connected to TreeWatering!");
                    }
                    else
                    {
                        Debug.LogError("TreeAnchor was not found!");
                    }
                }
            }
        }
        else
        {
            spawnedPrefab.SetActive(true); //So it does not disapear when you look away
            Debug.Log("looked away from: " + imageName);
        }
    }

    private void OnDestroy()
    {
        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.RemoveListener(OnImageChanged);
        }
    }
}
