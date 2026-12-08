using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Попап сканування, індикатор розміщення та кнопка «Розмістити».
public class PlacementController : MonoBehaviour
{
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private PlaneController planeController;
    [SerializeField] private SelectionController selectionController;
    [SerializeField] private Camera arCamera;
    [SerializeField] private Transform indicator;
    [SerializeField] private GameObject scanPopup;
    [SerializeField] private Button placeButton;

    private readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();
    private PlaceableObject chosenPrefab;
    private bool hasTarget;
    private Pose targetPose;

    private void Update()
    {
        scanPopup.SetActive(!planeController.HasTrackedPlane);

        Vector2 screenCenter = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f);
        hasTarget = planeController.HasTrackedPlane
            && raycastManager.Raycast(screenCenter, hits, TrackableType.PlaneWithinPolygon);

        if (hasTarget)
        {
            targetPose = hits[0].pose;
            indicator.SetPositionAndRotation(targetPose.position, targetPose.rotation);
        }

        indicator.gameObject.SetActive(hasTarget);
        placeButton.interactable = hasTarget && chosenPrefab != null;
    }

    public void ChoosePrefab(PlaceableObject prefab) => chosenPrefab = prefab;

    // Викликається кнопкою «Розмістити».
    public void Place()
    {
        if (!hasTarget || chosenPrefab == null) return;

        Vector3 toCamera = Vector3.ProjectOnPlane(arCamera.transform.position - targetPose.position, Vector3.up);
        Quaternion facing = toCamera.sqrMagnitude > 0.001f
            ? Quaternion.LookRotation(toCamera)
            : Quaternion.identity;

        PlaceableObject placed = Instantiate(chosenPrefab, targetPose.position, facing);
        selectionController.Select(placed);
    }
}
