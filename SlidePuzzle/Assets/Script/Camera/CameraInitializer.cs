using UnityEngine;

[ExecuteAlways]
public class GridCameraInitializer : MonoBehaviour
{
    [Header("Grid Reference")]
    public GridManager gridManager;

    [Header("Camera Settings")]
    public float radius = 5f;      // 摄像机离网格中心的水平距离
    public float height = 10f;     // 摄像机高度（Y轴）
    public float initialAngle = 45f; // 初始俯视方向的Y角度，匹配第一次旋转

    void Start()
    {
        if (gridManager == null)
        {
            Debug.LogError("请在Inspector中拖入 GridManager!");
            return;
        }

        // 计算网格中心
        Vector3 center = gridManager.transform.position
                         + gridManager.Width * gridManager.CellSize / 2f * Vector3.right
                         + gridManager.Height * gridManager.CellSize / 2f * Vector3.forward;

        // 将初始角度转换为弧度
        float rad = initialAngle * Mathf.Deg2Rad;

        // 计算初始相机位置（围绕中心的X,Z平面，Y为height）
        Vector3 camPos = new Vector3(
            center.x - radius * Mathf.Sin(rad),
            height,
            center.z - radius * Mathf.Cos(rad)
        );

        transform.position = camPos;

        // 让相机看向网格中心
        transform.LookAt(center);
    }
}