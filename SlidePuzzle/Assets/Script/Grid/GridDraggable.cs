using UnityEngine;

public class GridDraggable : MonoBehaviour
{
    public GridManager gridManager;
    public float moveSpeed = 15f;

    private bool isDragging = false;
    private Vector3 targetWorldPos;

    private Vector2Int currentGridPos;     // 当前所在格子
    private Vector2Int originalGridPos;    // 拖拽开始时的格子

    void Start()
    {
        currentGridPos = gridManager.WorldToGrid(transform.position);
        targetWorldPos = gridManager.GridToWorld(currentGridPos);
        transform.position = targetWorldPos;
    }

    void Update()
    {
        // 平滑移动
        transform.position = Vector3.Lerp(transform.position, targetWorldPos, Time.deltaTime * moveSpeed);

        if (isDragging)
        {
            HandleDrag();
        }
    }

    void OnMouseDown()
    {
        isDragging = true;
        originalGridPos = currentGridPos;
    }

    void OnMouseUp()
    {
        isDragging = false;

        // 松手时吸附到最终格子
        currentGridPos = gridManager.WorldToGrid(transform.position);
        targetWorldPos = gridManager.GridToWorld(currentGridPos);
    }

    void HandleDrag()
    {
        Vector3 mouseWorld = GetMouseWorldPosition();

        Vector2Int nearestGrid = gridManager.WorldToGrid(mouseWorld);

        // 只允许移动到相邻格子（上下左右）
        Vector2Int delta = nearestGrid - originalGridPos;

        if (Mathf.Abs(delta.x) + Mathf.Abs(delta.y) == 1)
        {
            targetWorldPos = gridManager.GridToWorld(nearestGrid);
        }
        else
        {
            // 不合法则回到原格子
            targetWorldPos = gridManager.GridToWorld(originalGridPos);
        }
    }

    Vector3 GetMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        Plane plane = new Plane(Vector3.up, Vector3.zero);

        if (plane.Raycast(ray, out float distance))
        {
            return ray.GetPoint(distance);
        }

        return transform.position;
    }
}