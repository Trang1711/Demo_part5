using UnityEngine;

public class RotateByMouse : MonoBehaviour
{
	public float currentAngle;

	void Update()
	{
		// Lấy vị trí chuột trong world
		Vector3 mousePos = Input.mousePosition;
		mousePos.z = 10f; // khoảng cách từ camera

		Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mousePos);

		// Vector từ Player tới chuột
		Vector2 direction = mouseWorldPos - transform.position;

		// Tính góc SignedAngle so với hướng UP
		currentAngle = Vector2.SignedAngle(Vector2.up, direction);

		// Xoay Player
		transform.rotation = Quaternion.Euler(0, 0, currentAngle);
	}
}