using UnityEngine;
using System;

public class InputManager : MonoBehaviour
{
    // ✅ ایونت‌ها باید static باشن
    public static event Action<Vector2> OnTap;
    public static event Action<SwipeData> OnSwipe;

    [Header("Tap Detection")]
    [SerializeField] private float tapMaxTime = 0.3f;
    [SerializeField] private float tapMaxDistance = 20f;

    [Header("Swipe Detection")]
    [SerializeField] private float swipeMinDistance = 50f;

    private Vector2 startPos;
    private float startTime;
    private bool isTracking;

    private void Update()
    {
#if UNITY_EDITOR
        HandleMouse();
#else
        HandleTouch();
#endif
    }

    void HandleMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            startPos = Input.mousePosition;
            startTime = Time.time;
            isTracking = true;
        }

        if (Input.GetMouseButtonUp(0) && isTracking)
        {
            ProcessInput(Input.mousePosition);
            isTracking = false;
        }
    }

    void HandleTouch()
    {
        if (Input.touchCount == 0) return;

        Touch t = Input.GetTouch(0);

        if (t.phase == TouchPhase.Began)
        {
            startPos = t.position;
            startTime = Time.time;
            isTracking = true;
        }

        if ((t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) && isTracking)
        {
            ProcessInput(t.position);
            isTracking = false;
        }
    }

    void ProcessInput(Vector2 endPos)
    {
        float time = Time.time - startTime;
        float dist = Vector2.Distance(startPos, endPos);

        if (time <= tapMaxTime && dist <= tapMaxDistance)
        {
            OnTap?.Invoke(endPos);
            return;
        }

        if (dist >= swipeMinDistance)
        {
            SwipeData swipe = new SwipeData
            {
                startPos = startPos,
                endPos = endPos,
                direction = (endPos - startPos).normalized,
                distance = dist,
                duration = time
            };

            OnSwipe?.Invoke(swipe);
        }
    }
}
