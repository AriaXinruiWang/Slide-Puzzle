using UnityEngine;

public class CameraRotate : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float rotationSpeed = 5f;   // 旋转动画速度

    [Header("Grid Reference")]
    public GridManager gridManager;    // 拖入 GridManager

    private float targetYAngle;
    private float currentYAngle;
    private bool isRotating = false;
    private Vector3 gridCenter;
    
    public float initialAngle = 45f;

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

        // 使用相机当前的实际角度作为初始角度，而不是硬编码值
        // 这样可以确保与CameraInitializer设置的初始位置一致
        Vector3 dir = transform.position - gridCenter;
        currentYAngle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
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

        // 计算旋转后的相机位置
        float radius = Vector3.Distance(transform.position, gridCenter);
        float rad = currentYAngle * Mathf.Deg2Rad;

        Vector3 newPos = new Vector3(
            gridCenter.x - radius * Mathf.Sin(rad),
            transform.position.y, // 保持高度不变
            gridCenter.z - radius * Mathf.Cos(rad)
        );

        transform.position = newPos;
        transform.LookAt(gridCenter);

        // 检查是否完成旋转
        if (Mathf.Abs(Mathf.DeltaAngle(currentYAngle, targetYAngle)) < 0.5f)
        {
            currentYAngle = targetYAngle;
            isRotating = false;
        }
    }
}