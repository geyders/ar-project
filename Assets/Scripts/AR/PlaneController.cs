using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

// Керує видимістю площин і повідомляє, чи є хоч одна відстежувана площина.
public class PlaneController : MonoBehaviour
{
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private TMP_Text toggleButtonLabel;

    private bool planesVisible = true;

    public bool HasTrackedPlane { get; private set; }

    private void Update()
    {
        HasTrackedPlane = false;
        foreach (ARPlane plane in planeManager.trackables)
        {
            bool isTracked = plane.trackingState == TrackingState.Tracking && plane.subsumedBy == null;
            HasTrackedPlane |= isTracked;
            plane.gameObject.SetActive(planesVisible && isTracked);
        }
    }

    // Викликається кнопкою «Показати/сховати площини».
    public void TogglePlanes()
    {
        planesVisible = !planesVisible;
        toggleButtonLabel.text = planesVisible ? "Сховати площини" : "Показати площини";
    }
}
