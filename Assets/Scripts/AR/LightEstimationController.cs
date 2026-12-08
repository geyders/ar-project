using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.XR.ARFoundation;

// Переносить оцінку реального освітлення на сцену, тому змінюються всі об'єкти.
public class LightEstimationController : MonoBehaviour
{
    [SerializeField] private ARCameraManager cameraManager;
    [SerializeField] private Light sceneLight;
    [SerializeField] private TMP_Text debugText;
    [SerializeField] private GameObject debugPanel;
    [SerializeField] private float lightMultiplier = 2f;
    [SerializeField] private float ambientMultiplier = 1.5f;

    private float brightness = 0.5f;
    private Color colorCorrection = Color.white;

    private void OnEnable()
    {
        cameraManager.requestedLightEstimation =
            LightEstimation.AmbientIntensity | LightEstimation.AmbientColor;
        cameraManager.frameReceived += OnFrameReceived;
        RenderSettings.ambientMode = AmbientMode.Flat;
        debugPanel.SetActive(false);
    }

    private void OnDisable() => cameraManager.frameReceived -= OnFrameReceived;

    private void OnFrameReceived(ARCameraFrameEventArgs args)
    {
        ARLightEstimationData estimation = args.lightEstimation;
        if (estimation.averageBrightness.HasValue) brightness = estimation.averageBrightness.Value;
        if (estimation.colorCorrection.HasValue) colorCorrection = estimation.colorCorrection.Value;

        // Альфа colorCorrection містить інтенсивність, а не прозорість.
        Color tint = new Color(colorCorrection.r, colorCorrection.g, colorCorrection.b, 1f);

        sceneLight.intensity = brightness * lightMultiplier;
        sceneLight.color = tint;
        RenderSettings.ambientLight = tint * (brightness * ambientMultiplier);

        debugText.text = estimation.averageBrightness.HasValue
            ? $"Ambient Intensity: {brightness:F2}\nAmbient Color: R {tint.r:F2}  G {tint.g:F2}  B {tint.b:F2}"
            : "Оцінка освітлення поки недоступна";
    }

    // Викликається кнопкою «Debug».
    public void ToggleDebug() => debugPanel.SetActive(!debugPanel.activeSelf);
}
