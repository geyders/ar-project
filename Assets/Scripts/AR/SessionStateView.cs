using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

// Показує поточний стан AR-сесії на екрані.
public class SessionStateView : MonoBehaviour
{
    [SerializeField] private TMP_Text stateText;

    private void OnEnable()
    {
        ARSession.stateChanged += OnStateChanged;
        Show(ARSession.state);
    }

    private void OnDisable() => ARSession.stateChanged -= OnStateChanged;

    private void OnStateChanged(ARSessionStateChangedEventArgs args) => Show(args.state);

    private void Show(ARSessionState state) => stateText.text = $"AR: {state}";
}
