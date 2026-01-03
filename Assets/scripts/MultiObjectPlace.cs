using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using TMPro; // Optional – for UI text feedback

[RequireComponent(typeof(ARRaycastManager))]
public class MultiObjectPlace : MonoBehaviour
{
    [Header("Prefabs to Place")]
    [SerializeField] private GameObject[] objectsToPlace; // Array of prefabs to spawn

    //[Header("UI Feedback (Optional)")]
    //[SerializeField] private TextMeshProUGUI selectedObjectText; // Optional text display

    private int currentObjectIndex = 0; // Which object is active
    private ARRaycastManager raycastManager;
    private static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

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

    // Handles mouse click for testing in Editor
    private void HandleMouseClick()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            PlaceObject(hit.point, Quaternion.identity);
        }
    }

    // Handles tap input for mobile devices
    private void HandleTouchInput()
    {
        if (Touchscreen.current == null || !Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            return;

        Vector2 touchPosition = Touchscreen.current.primaryTouch.position.ReadValue();

        if (raycastManager.Raycast(touchPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            PlaceObject(hitPose.position, hitPose.rotation);
        }
    }

    // Instantiates the currently selected object
    private void PlaceObject(Vector3 position, Quaternion rotation)
    {
        if (objectsToPlace == null || objectsToPlace.Length == 0)
        {
            Debug.LogWarning("No objects assigned to place!");
            return;
        }

        GameObject prefabToPlace = objectsToPlace[currentObjectIndex];

        if (prefabToPlace != null)
        {
            Instantiate(prefabToPlace, position, rotation);
        }
        else
        {
            Debug.LogWarning($"Object at index {currentObjectIndex} is null!");
        }
    }

    // Called from UI buttons to select a specific prefab
    public void SelectObject(int index)
    {
        if (index >= 0 && index < objectsToPlace.Length)
        {
            currentObjectIndex = index;
            string objectName = objectsToPlace[currentObjectIndex].name;

            Debug.Log("Selected object: " + objectName);

            // Optional: Update on-screen UI text
            //if (selectedObjectText != null)
            //    selectedObjectText.text = "Selected: " + objectName;
        }
        else
        {
            Debug.LogWarning("Invalid object index selected!");
        }
    }
}
