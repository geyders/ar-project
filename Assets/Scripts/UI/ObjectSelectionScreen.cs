using System;
using UnityEngine;
using UnityEngine.UI;

// Екран вибору: картки з превʼю, кожна відповідає своєму префабу.
public class ObjectSelectionScreen : MonoBehaviour
{
    [Serializable]
    private struct Card
    {
        public Button button;
        public PlaceableObject prefab;
    }

    [SerializeField] private PlacementController placementController;
    [SerializeField] private GameObject panel;
    [SerializeField] private Card[] cards;

    private void Awake()
    {
        foreach (Card card in cards)
        {
            PlaceableObject prefab = card.prefab;
            card.button.onClick.AddListener(() => Choose(prefab));
        }
        Close();
    }

    public void Open() => panel.SetActive(true);

    public void Close() => panel.SetActive(false);

    private void Choose(PlaceableObject prefab)
    {
        placementController.ChoosePrefab(prefab);
        Close();
    }
}
