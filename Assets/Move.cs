using UnityEngine;

public class MoveObject : MonoBehaviour
{
	[SerializeField] private float speed = 10.0f;

	void Update()
	{
		float moveHorizontal = Input.GetAxis("Horizontal");
		float moveVertical = Input.GetAxis("Vertical");

		Vector3 movement = new Vector3(moveHorizontal, 0.0f, moveVertical);
		transform.Translate(movement * speed * Time.deltaTime);
	}

	void Start()
	{
		// Đổi màu Cube thành màu đỏ
		GetComponent<Renderer>().material.color = Color.pink;
	}
}