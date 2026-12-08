using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Переводить вибраний об'єкт у режим «перед камерою» і повертає на площину.
public class CameraFollowController : MonoBehaviour
{
    [SerializeField] private Transform arCamera;
    [SerializeField] private SelectionController selectionController;
    [SerializeField] private Button followButton;
    [SerializeField] private TMP_Text buttonLabel;
    [SerializeField] private Vector3 offset = new Vector3(0f, -0.2f, 0.8f);
    [SerializeField] private float smoothSpeed = 5f;

    private PlaceableObject follower;
    private Vector3 planePosition;
    private Quaternion planeRotation;

    public bool IsFollowing(PlaceableObject target) => follower != null && follower == target;

    private void Update()
    {
        followButton.interactable = follower != null || selectionController.Selected != null;
        buttonLabel.text = follower != null ? "На площину" : "Слідувати";
    }

    private void LateUpdate()
    {
        if (follower == null) return;

        Vector3 target = arCamera.position
            + arCamera.right * offset.x
            + arCamera.up * offset.y
            + arCamera.forward * offset.z;
        float step = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);
        follower.transform.position = Vector3.Lerp(follower.transform.position, target, step);
    }

    // Викликається кнопкою «Слідувати».
    public void ToggleFollow()
    {
        if (follower != null)
        {
            follower.transform.SetPositionAndRotation(planePosition, planeRotation);
            follower = null;
            return;
        }

        follower = selectionController.Selected;
        if (follower == null) return;

        planePosition = follower.transform.position;
        planeRotation = follower.transform.rotation;
    }
}
