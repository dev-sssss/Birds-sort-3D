using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Camera cam;
    public float panSpeed = 0.01f;
    public float zoomSpeed = 0.1f;
    public float minY = -5f;
    public float maxY = 5f;
    public float minOrtho = 3f;
    public float maxOrtho = 10f;

    Vector3 lastPanPosition;
    int panFingerId; // touch mode
    bool isPanning;

    void Reset()
    {
        cam = Camera.main;
    }

    void Update()
    {
        // Touch controls
        if (Input.touchCount == 1)
        {
            var touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                lastPanPosition = touch.position;
                isPanning = true;
            }
            else if (touch.phase == TouchPhase.Moved && isPanning)
            {
                PanCamera(touch.position);
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isPanning = false;
            }
        }
        else if (Input.touchCount == 2)
        {
            // pinch
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);
            Vector2 prev0 = t0.position - t0.deltaPosition;
            Vector2 prev1 = t1.position - t1.deltaPosition;
            float prevMag = (prev0 - prev1).magnitude;
            float currentMag = (t0.position - t1.position).magnitude;
            float diff = prevMag - currentMag;
            Zoom(diff * zoomSpeed);
        }
        else
        {
            // mouse drag to pan for editor
            if (Input.GetMouseButtonDown(0))
            {
                lastPanPosition = Input.mousePosition;
                isPanning = true;
            }
            else if (Input.GetMouseButton(0) && isPanning)
            {
                PanCamera(Input.mousePosition);
            }
            else if (Input.GetMouseButtonUp(0)) isPanning = false;

            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (Mathf.Abs(scroll) > 0.001f) Zoom(scroll * 100f * zoomSpeed);
        }

        // clamp camera Y
        var p = transform.position;
        p.y = Mathf.Clamp(p.y, minY, maxY);
        transform.position = p;

        // clamp ortho size
        if (cam.orthographic)
        {
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minOrtho, maxOrtho);
        }
    }

    void PanCamera(Vector3 newPanPosition)
    {
        Vector3 offset = cam.ScreenToViewportPoint(lastPanPosition - newPanPosition);
        Vector3 move = new Vector3(0, offset.y * panSpeed * (cam.orthographic ? cam.orthographicSize : 1f), 0);
        transform.Translate(move, Space.World);
        lastPanPosition = newPanPosition;
    }

    void Zoom(float delta)
    {
        if (cam.orthographic)
        {
            cam.orthographicSize += delta * zoomSpeed;
            cam.orthographicSize = Mathf.Clamp(cam.orthographicSize, minOrtho, maxOrtho);
        }
        else
        {
            cam.fieldOfView += delta * zoomSpeed;
            cam.fieldOfView = Mathf.Clamp(cam.fieldOfView, 15f, 90f);
        }
    }
}
