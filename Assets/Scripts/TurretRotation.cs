using UnityEngine;

public class TurretRotation : MonoBehaviour
{
    [Header("Target & tốc độ xoay")]
    public Transform target;           // Đối tượng để turret nhìn vào
    public float rotationSpeed = 90f;  // độ/giây, dùng cho xoay mượt

    [Header("Chế độ xoay")]
    public bool smoothRotation = true; // true = xoay mượt, false = xoay trực tiếp (LookAt)

    private void Update()
    {
        if (target == null) return;

        // 1. Tính hướng từ turret tới target (chỉ trên mặt phẳng XZ)
        Vector3 direction = target.position - transform.position;
        direction.y = 0f; // khóa Y để chỉ xoay quanh trục đứng

        if (direction.sqrMagnitude < 0.0001f)
            return;

        // 2. Tính quaternion mục tiêu bằng LookRotation (same logic với LookAt)
        Quaternion targetRotation = Quaternion.LookRotation(direction, Vector3.up);

        if (smoothRotation)
        {
            // 3A. Xoay mượt (RotateTowards hoặc Slerp đều được)
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
            // Hoặc:
            // transform.rotation = Quaternion.Slerp(
            //     transform.rotation, targetRotation, rotationSpeed * Time.deltaTime / 180f);
        }
        else
        {
            // 3B. Xoay trực tiếp (tương đương LookAt ngay lập tức)
            transform.rotation = targetRotation;
        }

        // 4. Nhấn Space để chuyển giữa 2 chế độ
        if (Input.GetKeyDown(KeyCode.Space))
        {
            smoothRotation = !smoothRotation;
            Debug.Log("Smooth Rotation = " + smoothRotation);
        }
    }

    // Gizmo cho dễ quan sát
    private void OnDrawGizmos()
    {
        if (target == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, target.position);
    }
}
