using UnityEngine;

public class GridManager : MonoBehaviour
{
    [Header("Grid Size")]
    [SerializeField] private int width = 3;
    [SerializeField] private int height = 3;

    [Header("Cell Settings")]
    [SerializeField] private float cellSize = 1f;

    [Header("Grid Origin")]
    [SerializeField] private Vector3 origin = Vector3.zero;

    [Header("Gizmo")]
    [SerializeField] private Color gridColor = Color.white;

    // ===== 公共接口（给 Tile / NPC 用） =====

    public Vector3 GridToWorld(Vector2Int gridPos)
    {
        return origin + new Vector3(
            gridPos.x + 0.5f * cellSize,
            0f,
            gridPos.y + 0.5f * cellSize
        );
    }
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        Vector3 localPos = worldPos - origin;

        int x = Mathf.FloorToInt(localPos.x / cellSize);
        int y = Mathf.FloorToInt(localPos.z / cellSize);

        return new Vector2Int(x, y);
    }
    public bool IsInsideGrid(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < width &&
               pos.y >= 0 && pos.y < height;
    }

    public int Width => width;
    public int Height => height;
    public float CellSize => cellSize;

    // ===== Scene 视图可视化 =====

    private void OnDrawGizmos()
    {
        Gizmos.color = gridColor;

        // 画竖线
        for (int x = 0; x <= width; x++)
        {
            Vector3 start = origin + new Vector3(x * cellSize, 0f, 0f);
            Vector3 end   = origin + new Vector3(x * cellSize, 0f, height * cellSize);
            Gizmos.DrawLine(start, end);
        }

        // 画横线
        for (int y = 0; y <= height; y++)
        {
            Vector3 start = origin + new Vector3(0f, 0f, y * cellSize);
            Vector3 end   = origin + new Vector3(width * cellSize, 0f, y * cellSize);
            Gizmos.DrawLine(start, end);
        }
    }
}
