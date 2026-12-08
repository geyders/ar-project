using UnityEngine;

// Стан одного розміщеного об'єкта: виділення, матеріали, анімація, масштаб.
[RequireComponent(typeof(Collider))]
public class PlaceableObject : MonoBehaviour
{
    [SerializeField] private Transform visual;
    [SerializeField] private Renderer[] renderers;
    [SerializeField] private Material[] materialVariants;
    [SerializeField] private int materialSlot;
    [SerializeField] private GameObject selectionMarker;
    [SerializeField] private float minScale = 0.2f;
    [SerializeField] private float maxScale = 3f;
    [SerializeField] private float spinSpeed = 90f;
    [SerializeField] private float bounceHeight = 0.05f;
    [SerializeField] private float bounceSpeed = 4f;

    private Vector3 initialScale;
    private Vector3 visualPosition;
    private Quaternion visualRotation;
    private float scaleFactor = 1f;
    private float animationTime;
    private int materialIndex;
    private bool isAnimating;

    private void Awake()
    {
        initialScale = transform.localScale;
        visualPosition = visual.localPosition;
        visualRotation = visual.localRotation;
        SetSelected(false);
    }

    private void Update()
    {
        if (!isAnimating) return;

        animationTime += Time.deltaTime;
        visual.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        float lift = Mathf.Abs(Mathf.Sin(animationTime * bounceSpeed)) * bounceHeight;
        visual.localPosition = visualPosition + Vector3.up * lift;
    }

    public void SetSelected(bool selected) => selectionMarker.SetActive(selected);

    public void ScaleBy(float ratio)
    {
        scaleFactor = Mathf.Clamp(scaleFactor * ratio, minScale, maxScale);
        transform.localScale = initialScale * scaleFactor;
    }

    public void RotateAroundY(float degrees) => transform.Rotate(Vector3.up, degrees, Space.World);

    public void NextMaterial()
    {
        if (materialVariants.Length == 0) return;

        materialIndex = (materialIndex + 1) % materialVariants.Length;
        foreach (Renderer target in renderers)
        {
            Material[] materials = target.sharedMaterials;
            materials[materialSlot] = materialVariants[materialIndex];
            target.sharedMaterials = materials;
        }
    }

    public void ToggleAnimation()
    {
        isAnimating = !isAnimating;
        if (isAnimating) return;

        animationTime = 0f;
        visual.localPosition = visualPosition;
        visual.localRotation = visualRotation;
    }
}