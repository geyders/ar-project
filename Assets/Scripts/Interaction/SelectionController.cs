using UnityEngine;

// Зберігає, який об'єкт зараз вибраний.
public class SelectionController : MonoBehaviour
{
    public PlaceableObject Selected { get; private set; }

    public void Select(PlaceableObject target)
    {
        if (Selected == target) return;

        if (Selected != null) Selected.SetSelected(false);
        Selected = target;
        if (Selected != null) Selected.SetSelected(true);
    }
}
