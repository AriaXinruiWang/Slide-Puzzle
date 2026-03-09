using UnityEngine;

public class CameraPivotController : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 5f;   // 旋转动画速度

    [Header("Grid Reference")]
    public GridManager gridManager;    // 拖入 GridManager

    private float targetYAngle;
    private float currentYAngle;
    private bool isRotating = false;
    private Vector3 gridCenter;
    private Vector3 initialOffset;     // Camera Pivot到网格中心的初始偏移量

    void Start()
    {
        if (gridManager == null)
        {
            Debug.LogError("请在Inspector中拖入 GridManager!");
            return;
        }

        // 计算网格中心
        gridCenter = gridManager.transform.position + gridManager.Width * gridManager.CellSize / 2f * Vector3.right
                     + gridManager.Height * gridManager.CellSize / 2f * Vector3.forward;

        // 计算初始偏移量
        initialOffset = transform.position - gridCenter;

        // 初始角度（Camera Pivot绕Y旋转的角度）
        currentYAngle = transform.eulerAngles.y;
        targetYAngle = currentYAngle;
    }

    void Update()
    {
        HandleInput();
        SmoothRotate();
    }

    void HandleInput()
    {
        if (isRotating) return;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            targetYAngle -= 90f;
            isRotating = true;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            targetYAngle += 90f;
            isRotating = true;
        }
    }

    void SmoothRotate()
    {
        if (!isRotating) return;

        // 平滑插值角度
        currentYAngle = Mathf.LerpAngle(currentYAngle, targetYAngle, Time.deltaTime * rotationSpeed);

        // 计算旋转后的位置：围绕网格中心旋转初始偏移量
        Quaternion rotation = Quaternion.Euler(0, currentYAngle, 0);
        Vector3 rotatedOffset = rotation * initialOffset;
        transform.position = gridCenter + rotatedOffset;

        // 设置Camera Pivot的旋转
        transform.rotation = rotation;

        // 检查是否完成旋转
        if (Mathf.Abs(Mathf.DeltaAngle(currentYAngle, targetYAngle)) < 0.5f)
        {
            currentYAngle = targetYAngle;
            rotation = Quaternion.Euler(0, currentYAngle, 0);
            rotatedOffset = rotation * initialOffset;
            transform.position = gridCenter + rotatedOffset;
            transform.rotation = rotation;
            isRotating = false;
        }
    }
}
