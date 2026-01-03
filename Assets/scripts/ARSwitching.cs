using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARSwitching : MonoBehaviour
{
    private ARTrackedImageManager trackedImageManager;
    private ObjectPlace objectPlace;
    private ARPlaneManager planeManager;
    private ARSession arSession;

    void Awake()
    {
        // Get required components from XR Origin
        trackedImageManager = GetComponent<ARTrackedImageManager>();
        objectPlace = GetComponent<ObjectPlace>();
        planeManager = GetComponent<ARPlaneManager>();
        arSession = Object.FindFirstObjectByType<ARSession>(); // Safe modern Unity API

        if (trackedImageManager == null)
            Debug.LogWarning("⚠️ ARTrackedImageManager not found on XR Origin!");

        if (objectPlace == null)
            Debug.LogWarning("⚠️ ObjectPlace script not found on XR Origin!");

        if (planeManager == null)
            Debug.LogWarning("⚠️ ARPlaneManager not found on XR Origin!");

        if (arSession == null)
            Debug.LogWarning("⚠️ ARSession not found in scene!");
    }

    // --- Enable Image Tracking Mode ---
    public void ImageTrackingMode()
    {
        DisableAll();
        if (trackedImageManager != null)
            trackedImageManager.enabled = true;

        Debug.Log("✅ Switched to Image Tracking Mode");
    }

    // --- Enable Object Placement Mode ---
    public void ObjectPlacementMode()
    {
        DisableAll();
        if (objectPlace != null)
            objectPlace.enabled = true;

        if (planeManager != null)
        {
            planeManager.enabled = true;
            ToggleAllPlanes(true);
        }

        Debug.Log("✅ Switched to Object Placement Mode");
    }

    // --- Disable All AR Modes ---
    public void DisableAll()
    {
        // Disable all systems
        if (trackedImageManager != null)
            trackedImageManager.enabled = false;

        if (objectPlace != null)
            objectPlace.enabled = false;

        if (planeManager != null)
            planeManager.enabled = false;

        ToggleAllPlanes(false);

        // Destroy placed prefabs
        DestroySpawnedObjects();

        Debug.Log("❎ All AR Modes Disabled and all spawned prefabs destroyed");
    }

    // --- Reset AR Session to clear old data ---
    private void ResetARSession()
    {
        if (arSession == null) return;
        arSession.Reset();
        Debug.Log("♻️ AR Session Reset");
    }

    // --- Enable or Disable all detected planes ---
    private void ToggleAllPlanes(bool active)
    {
        if (planeManager == null) return;

        foreach (var plane in planeManager.trackables)
            plane.gameObject.SetActive(active);
    }

    // --- Destroy all placed prefabs (from ObjectPlace) ---
    private void DestroySpawnedObjects()
    {
        if (objectPlace != null && objectPlace.PlacedObject != null)
        {
            Destroy(objectPlace.PlacedObject);
            objectPlace.ClearPlacedObject();
        }
    }
}
