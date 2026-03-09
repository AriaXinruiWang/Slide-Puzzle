using UnityEngine;

public class MouseDragCamera : MonoBehaviour
{
    [Header("Zoom")]
    public float zoomSpeed = 10f;
    public float minDistance = 3f;
    public float maxDistance = 20f;

    private float yaw = 0f;
    private float pitch = 0f;

    private Vector3 initialPosition;
    private float currentDistance;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        initialPosition = transform.position;
        currentDistance = 0f;
        
    }

    void Update()
    {
        HandleZoom();
    }
    
    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (Mathf.Abs(scroll) > 0.01f)
        {
            transform.position += transform.forward * scroll * zoomSpeed;
        }
    }
}