using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

[RequireComponent(typeof(ARRaycastManager))]
public class ObjectPlace : MonoBehaviour
{
    [Header("Objects to Place")]
    [SerializeField] private GameObject[] objectsToPlace; // Prefab list

    private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private int selectedIndex = -1; // No selection initially
    private GameObject placedObject; // Currently placed object
                                     // Add a public property to expose the placedObject field
    public GameObject PlacedObject
    {
        get { return placedObject; }
    }

    void Awake()
    {
        raycastManager = GetComponent<ARRaycastManager>();


    }

    void Update()
    {
#if UNITY_EDITOR
        HandleMouseClick();
#else
        HandleTouchInput();
#endif
    }

    // --- Mouse Input (for Editor testing) ---
    private void HandleMouseClick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        if (selectedIndex < 0) return; // Only work when index is chosen

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            PlaceSelectedObject(hit.point, Quaternion.identity);
        }
    }

    // --- Touch Input (for device) ---
    private void HandleTouchInput()
    {
        if (Touchscreen.current == null || !Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            return;

        if (selectedIndex < 0) return; // Only work when index is chosen

        Vector2 touchPosition = Touchscreen.current.primaryTouch.position.ReadValue();
        if (raycastManager.Raycast(touchPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            PlaceSelectedObject(hitPose.position, hitPose.rotation);
        }
    }

    // --- Place or Replace Object ---
    private void PlaceSelectedObject(Vector3 position, Quaternion rotation)
    {
        if (objectsToPlace == null || objectsToPlace.Length == 0)
        {
            Debug.LogWarning("No objects assigned in array!");
            return;
        }

        if (selectedIndex < 0 || selectedIndex >= objectsToPlace.Length)
        {
            Debug.LogWarning("Invalid object index!");
            return;
        }

        // Destroy old object if any
        if (placedObject != null)
        {
            Destroy(placedObject);
            placedObject = null;
        }

        // Instantiate new selected object
        GameObject prefab = objectsToPlace[selectedIndex];
        placedObject = Instantiate(prefab, position, rotation);
        Debug.Log($"Placed object index {selectedIndex}");
    }

    public void ClearPlacedObject()
    {
        placedObject = null;
    }

    // --- Call this from UI buttons ---
    public void PlaceObjectByIndex(int index)
    {
        if (index < 0 || index >= objectsToPlace.Length)
        {
            Debug.LogWarning("Invalid index called!");
            return;
        }

        selectedIndex = index;
        Debug.Log($"Selected object index set to {index}");
    }
}
