using UnityEngine;

public class SlashTrailFollow : MonoBehaviour
{
    [SerializeField] private TrailRenderer trail;
    [SerializeField] private Camera cam;
    [SerializeField] private float zDepth = 0f;
    [SerializeField] private bool useMouseInEditor = true;

    private bool dragging;
    private Vector3 lastPos;

    private void Awake()
    {
        if (trail == null) trail = GetComponent<TrailRenderer>();
        if (cam == null) cam = Camera.main;

        if (trail != null)
        {
            trail.emitting = false;
            trail.Clear();
        }
    }

    private void Update()
    {
        if (Input.touchCount > 0)
        {
            Touch t = Input.GetTouch(0);

            if (t.phase == TouchPhase.Began) Begin(t.position);
            if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary) Move(t.position);
            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) End(t.position);

            return;
        }

        if (!useMouseInEditor) return;

        if (Input.GetMouseButtonDown(0)) Begin(Input.mousePosition);
        if (Input.GetMouseButton(0)) Move(Input.mousePosition);
        if (Input.GetMouseButtonUp(0)) End(Input.mousePosition);
    }

    private void Begin(Vector2 screenPos)
    {
        dragging = true;

        Vector3 p = ScreenToWorld(screenPos);
        transform.position = p;
        lastPos = p;

        if (trail != null)
        {
            trail.emitting = false;
            trail.Clear();
            trail.emitting = true;
        }
    }

    private void Move(Vector2 screenPos)
    {
        if (!dragging) return;

        Vector3 p = ScreenToWorld(screenPos);

        if ((p - lastPos).sqrMagnitude > 0.000001f)
        {
            transform.position = p;
            lastPos = p;
        }
    }

    private void End(Vector2 screenPos)
    {
        if (!dragging) return;

        dragging = false;
        transform.position = ScreenToWorld(screenPos);

        if (trail != null)
            trail.emitting = false;
    }

    private Vector3 ScreenToWorld(Vector2 screenPos)
    {
        if (cam == null) cam = Camera.main;
        Vector3 w = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
        w.z = zDepth;
        return w;
    }
}
