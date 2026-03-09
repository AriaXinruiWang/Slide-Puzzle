using UnityEngine;

[ExecuteAlways] // 在编辑模式下也生效
public class GridSnapper : MonoBehaviour
{
    public GridManager gridManager;

    private void Reset()
    {
        if (gridManager == null)
            gridManager = FindObjectOfType<GridManager>();
    }

    private void OnValidate()
    {
        SnapToGrid();
    }

#if UNITY_EDITOR
    private void Update()
    {
        // if (!Application.isPlaying)
        // {
            SnapToGrid();
        // }
    }
#endif

    public void SnapToGrid()
    {
        if (gridManager == null) return;

        Vector2Int nearestGrid = gridManager.WorldToGrid(transform.position);
        transform.position = gridManager.GridToWorld(nearestGrid);

        // // 如果模型上有 GridTile 脚本，也更新 gridPos
        // GridTile tile = GetComponent<GridTile>();
        // if (tile != null)
        // {
        //     tile.gridPos = nearestGrid;
        // }
    }
}