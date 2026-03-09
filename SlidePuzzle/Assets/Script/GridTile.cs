using UnityEngine;

[RequireComponent(typeof(Collider))]
public class GridTile : MonoBehaviour
{
    [Header("Grid Info")]
    public Vector2Int gridPos;       // 当前格子坐标
    public float snapSpeed = 10f;    // 吸附速度
    public bool onlyAdjacent = true; // 是否只允许移动到相邻格子

    private Vector3 targetPos;       // 目标格子位置
    private bool isDragging = false;
    private GridManager gridManager;

    void Start()
    {
        gridManager = FindObjectOfType<GridManager>();
        if (gridManager == null)
        {
            Debug.LogError("GridManager not found in the scene!");
            return;
        }

        // 根据当前位置初始化gridPos
        gridPos = gridManager.WorldToGrid(transform.position);
        targetPos = gridManager.GridToWorld(gridPos);
        transform.position = targetPos;
    }

    void Update()
    {
        if (gridManager == null) return;

        if (isDragging)
        {
            // 拖动时：直接跟随鼠标
            transform.position = GetMouseWorldPosition();
        }
        else
        {
            // 非拖动时：平滑吸附到目标格子
            if (Vector3.Distance(transform.position, targetPos) > 0.001f)
            {
                transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * snapSpeed);
            }
        }
    }

    private void OnMouseDown()
    {
        isDragging = true;
    }

    private void OnMouseUp()
    {
        if (!isDragging) return;
        isDragging = false;

        // 计算鼠标位置最近的格子
        Vector3 mouseWorld = GetMouseWorldPosition();
        Vector2Int nearestGrid = gridManager.WorldToGrid(mouseWorld);

        if (onlyAdjacent)
        {
            // 限制只能移动到相邻格子（上下左右）
            Vector2Int delta = nearestGrid - gridPos;
            if (Mathf.Abs(delta.x) + Mathf.Abs(delta.y) != 1)
            {
                // 不是相邻格子，弹回原位置
                targetPos = gridManager.GridToWorld(gridPos);
                return;
            }
        }

        // 更新格子坐标和目标位置
        gridPos = nearestGrid;
        targetPos = gridManager.GridToWorld(gridPos);
    }

    // 获取鼠标在水平面(XZ平面)上的世界坐标
    private Vector3 GetMouseWorldPosition()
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
