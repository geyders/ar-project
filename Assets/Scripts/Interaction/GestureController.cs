using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

// Тап (вибір), подвійний і потрійний тап, перетягування, pinch і обертання.
public class GestureController : MonoBehaviour
{
    private enum TwoFingerMode { Undecided, Pinch, Rotate }

    [SerializeField] private Camera arCamera;
    [SerializeField] private ARRaycastManager raycastManager;
    [SerializeField] private SelectionController selectionController;
    [SerializeField] private CameraFollowController followController;
    [SerializeField] private float tapMaxMovement = 25f;
    [SerializeField] private float tapMaxDuration = 0.3f;
    [SerializeField] private float multiTapWindow = 0.35f;
    [SerializeField] private float gestureLockDistance = 20f;

    private readonly List<ARRaycastHit> planeHits = new List<ARRaycastHit>();
    private readonly List<RaycastResult> uiHits = new List<RaycastResult>();

    private PlaceableObject touchedObject;
    private bool ignoreUntilRelease;
    private bool isDragging;

    private PlaceableObject tappedObject;
    private int tapCount;
    private float lastTapTime;

    private TwoFingerMode mode;
    private Vector2 accumulated;

    private void OnEnable() => EnhancedTouchSupport.Enable();

    private void OnDisable() => EnhancedTouchSupport.Disable();

    private void Update()
    {
        ResolveTaps();

        var touches = Touch.activeTouches;
        if (touches.Count == 0)
        {
            ignoreUntilRelease = false;
            return;
        }

        if (touches.Count >= 2)
        {
            // Після двох пальців той, що залишився, не повинен тягнути об'єкт.
            if (!ignoreUntilRelease)
            {
                bool startedOnUi = IsOverUi(touches[0].startScreenPosition) || IsOverUi(touches[1].startScreenPosition);
                if (startedOnUi) ignoreUntilRelease = true;
                else HandleTwoFingers(touches[0], touches[1]);
            }
            touchedObject = null;
            if (touches[0].phase == TouchPhase.Ended || touches[1].phase == TouchPhase.Ended)
                ignoreUntilRelease = true;
            return;
        }

        HandleOneFinger(touches[0]);
    }

    private void HandleOneFinger(Touch touch)
    {
        if (touch.phase == TouchPhase.Began)
        {
            ignoreUntilRelease = IsOverUi(touch.screenPosition);
            touchedObject = ignoreUntilRelease ? null : FindObject(touch.screenPosition);
            isDragging = false;
            mode = TwoFingerMode.Undecided;
            accumulated = Vector2.zero;
        }

        if (ignoreUntilRelease || touchedObject == null) return;

        float movement = Vector2.Distance(touch.screenPosition, touch.startScreenPosition);
        if (movement > tapMaxMovement) isDragging = true;

        if (isDragging) Drag(touch.screenPosition);

        bool isTap = touch.phase == TouchPhase.Ended && !isDragging
            && touch.time - touch.startTime <= tapMaxDuration;
        if (isTap) RegisterTap(touchedObject);
    }

    private void Drag(Vector2 screenPosition)
    {
        PlaceableObject selected = selectionController.Selected;
        if (touchedObject != selected || followController.IsFollowing(selected)) return;

        if (raycastManager.Raycast(screenPosition, planeHits, TrackableType.PlaneWithinPolygon))
            selected.transform.position = planeHits[0].pose.position;
    }

    private void RegisterTap(PlaceableObject target)
    {
        tapCount = target == tappedObject ? tapCount + 1 : 1;
        tappedObject = target;
        lastTapTime = Time.unscaledTime;
        selectionController.Select(target);
    }

    // Дія виконується лише після паузи, щоб потрійний тап не запускав подвійний.
    private void ResolveTaps()
    {
        if (tapCount == 0 || Time.unscaledTime - lastTapTime < multiTapWindow) return;
        if (Touch.activeTouches.Count > 0) return;

        if (tappedObject != null)
        {
            if (tapCount == 2) tappedObject.NextMaterial();
            else if (tapCount >= 3) tappedObject.ToggleAnimation();
        }

        tapCount = 0;
        tappedObject = null;
    }

    private void HandleTwoFingers(Touch first, Touch second)
    {
        PlaceableObject selected = selectionController.Selected;
        if (selected == null) return;

        if (first.phase == TouchPhase.Began || second.phase == TouchPhase.Began)
        {
            mode = TwoFingerMode.Undecided;
            accumulated = Vector2.zero;
            return;
        }

        Vector2 current = second.screenPosition - first.screenPosition;
        Vector2 previous = current - (second.delta - first.delta);
        if (current.sqrMagnitude < 1f || previous.sqrMagnitude < 1f) return;

        if (mode == TwoFingerMode.Undecided)
        {
            // Рух уздовж лінії між пальцями означає pinch, упоперек - обертання.
            Vector2 axis = previous.normalized;
            Vector2 across = new Vector2(-axis.y, axis.x);
            Vector2 change = current - previous;
            accumulated.x += Vector2.Dot(change, axis);
            accumulated.y += Vector2.Dot(change, across);

            if (accumulated.magnitude < gestureLockDistance) return;
            mode = Mathf.Abs(accumulated.x) > Mathf.Abs(accumulated.y)
                ? TwoFingerMode.Pinch
                : TwoFingerMode.Rotate;
        }

        if (mode == TwoFingerMode.Pinch)
            selected.ScaleBy(current.magnitude / previous.magnitude);
        else
            selected.RotateAroundY(-Vector2.SignedAngle(previous, current));
    }

    private PlaceableObject FindObject(Vector2 screenPosition)
    {
        Ray ray = arCamera.ScreenPointToRay(screenPosition);
        return Physics.Raycast(ray, out RaycastHit hit)
            ? hit.collider.GetComponentInParent<PlaceableObject>()
            : null;
    }

    private bool IsOverUi(Vector2 screenPosition)
    {
        var pointer = new PointerEventData(EventSystem.current) { position = screenPosition };
        uiHits.Clear();
        EventSystem.current.RaycastAll(pointer, uiHits);
        return uiHits.Count > 0;
    }
}
