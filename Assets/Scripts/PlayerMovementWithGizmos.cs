using UnityEngine;

public class PlayerMovementLab2 : MonoBehaviour
{
	public float moveSpeed = 5f;

	private Vector3 inputVector;
	private Vector3 moveDirection;

	private void Update()
	{
		// 1. Đọc input WASD / mũi tên
		float h = Input.GetAxisRaw("Horizontal"); // A/D
		float v = Input.GetAxisRaw("Vertical");   // W/S

		inputVector = new Vector3(h, 0f, v);

		// 2. Nếu input khác (0,0) thì normalize để giữ tốc độ đều
		if (inputVector.sqrMagnitude > 0.001f)
		{
			moveDirection = inputVector.normalized; // normalize rất quan trọng ở đây
		}
		else
		{
			moveDirection = Vector3.zero;
		}

		// 3. Cập nhật vị trí
		transform.position += moveDirection * moveSpeed * Time.deltaTime;
	}

	private void OnDrawGizmos()
	{
		// Vẽ hướng di chuyển (debug)
		if (moveDirection.sqrMagnitude > 0.001f)
		{
			Gizmos.color = Color.red;
			Gizmos.DrawLine(transform.position, transform.position + moveDirection * 2f);
			Gizmos.DrawSphere(transform.position + moveDirection * 2f, 0.1f);
		}
	}
}
