
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTracker : MonoBehaviour
{
    public TreeWatering treeWatering;
    public TreeHealth treeHealth;
    public TreeFertiliser treeFertiliser;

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
                if (spawnedPrefab != null)
                {
                    if (treeWatering != null &&
                        treeWatering.TreeTransform == spawnedPrefab.transform)
                    {
                        treeWatering.TreeTransform = null;
                    }

                    if (treeFertiliser != null &&
                        treeFertiliser.TreeTransform == spawnedPrefab.transform)
                    {
                        treeFertiliser.TreeTransform = null;
                    }

                    Destroy(spawnedPrefab);
                }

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

        GameObject prefab;

        // Select the tree prefab based on growth stage.
        if (imageName == "MoneyTree")
        {
            prefab = treeWatering.GetTreePrefab();
        }
        // Use the original prefab lookup for other images.
        else
        {
            if (!prefabLookup.TryGetValue(imageName, out prefab))
            {
                Debug.LogError("No prefab found for: " + imageName);
                return;
            }
        }

        if (prefab == null)
            return;

        // Check whether this physical image already has a spawned object.
        if (spawnedPrefabs.TryGetValue(id, out GameObject spawnedPrefab))
        {
            if (imageName == "MoneyTree" &&
                spawnedPrefab != null &&
                spawnedPrefab.name != prefab.name)
            {
                if (treeWatering != null &&
                    treeWatering.TreeTransform == spawnedPrefab.transform)
                {
                    treeWatering.TreeTransform = null;
                }

                if (treeFertiliser != null &&
                    treeFertiliser.TreeTransform == spawnedPrefab.transform)
                {
                    treeFertiliser.TreeTransform = null;
                }

                Destroy(spawnedPrefab);
                spawnedPrefabs.Remove(id);
                spawnedPrefab = null;
            }

            // Only connect the UI when spawning the Money Tree.
            if (imageName == "MoneyTree" && spawnedPrefab != null)
            {
                TreeWorldSpaceUI worldUI =
                    spawnedPrefab.GetComponentInChildren<TreeWorldSpaceUI>(true);

                if (worldUI != null)
                {
                    if (treeFertiliser != null)
                        treeFertiliser.ConnectSoilSlider(worldUI);

                    if (treeWatering != null)
                    {
                        treeWatering.ConnectHydrationSlider(worldUI);
                        treeWatering.InitializeTreeUI();
                    }

                    Debug.Log("World Space UI connected!");
                }
                else
                {
                    Debug.LogError(
                        "TreeWorldSpaceUI not found in: " + spawnedPrefab.name
                    );
                }
            }
        }
        else
        {
            spawnedPrefab = null;
        }

        // Create a new instance if one does not exist.

        if (spawnedPrefab == null)
        {
            spawnedPrefab = Instantiate(prefab, trackedImage.transform);

            spawnedPrefab.name = prefab.name;

            spawnedPrefab.transform.localPosition = prefab.transform.localPosition;
            spawnedPrefab.transform.localRotation = prefab.transform.localRotation;
            spawnedPrefab.transform.localScale = prefab.transform.localScale;

            spawnedPrefabs[id] = spawnedPrefab;

            Debug.Log("Created prefab for: " + imageName);

            // Connect the World Space Canvas sliders.
            TreeWorldSpaceUI worldUI =
                spawnedPrefab.GetComponentInChildren<TreeWorldSpaceUI>(true);

            if (worldUI != null)
            {
                if (treeFertiliser != null)
                    treeFertiliser.ConnectSoilSlider(worldUI);

                if (treeWatering != null)
                    treeWatering.ConnectHydrationSlider(worldUI);

                Debug.Log("World Space UI connected!");
            }
            else
            {
                Debug.LogError("TreeWorldSpaceUI not found in spawned prefab!");
            }
        }

        if (trackedImage.trackingState == TrackingState.Tracking)
        {
            spawnedPrefab.SetActive(true);

            // Find WateringSpawnPoint using its Tag.
            if (spawnedPrefab.CompareTag("WateringSpawnPoint"))
            {
                if (treeWatering != null)
                {
                    treeWatering.WateringSpawnPoint = spawnedPrefab.transform;
                }
            }
            if (spawnedPrefab.CompareTag("FertilisingSpawnPoint"))
            {
                if (treeFertiliser != null)
                {
                    treeFertiliser.FertiliserSpawnPoint = spawnedPrefab.transform;
                }
            }

            // Detect the tree using its Tag.
            if (spawnedPrefab.CompareTag("Tree"))
            {
                if (treeWatering != null && treeFertiliser != null)
                {
                    treeWatering.TreeTransform = spawnedPrefab.transform;
                    treeFertiliser.TreeTransform = spawnedPrefab.transform;


                    TreeAnchor anchor = spawnedPrefab.GetComponent<TreeAnchor>();

                    if (anchor != null)
                    {
                        anchor.treeWatering = treeWatering;
                        anchor.treeHealth = treeHealth;
                        anchor.treeFertiliser = treeFertiliser;
                        //Debug.Log("TreeAnchor connected to TreeWatering!");
                    }
                    else
                    {
                        Debug.LogError("TreeAnchor was not found on the parent!");
                    }
                }
                else
                {
                    Debug.LogError("TreeWatering is not assigned in ImageTracker!");
                }
            }
        }
        else
        {
            spawnedPrefab.SetActive(false);
        }
    }


    private void OnDestroy()
    {
        if (trackedImageManager != null)
        {
            trackedImageManager.trackablesChanged.RemoveListener(OnImageChanged);
        }
    }

    public void RefreshTreePrefabs()
    {
        foreach (ARTrackedImage trackedImage in trackedImageManager.trackables)
        {
            if (trackedImage.referenceImage.name == "MoneyTree")
            {
                UpdateImage(trackedImage);
            }
        }
    }
}
