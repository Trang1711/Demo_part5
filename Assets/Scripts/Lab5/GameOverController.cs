using UnityEngine;

public class GameOverController : MonoBehaviour
{
	public PlayerHealth playerHealth;
	public GameObject gameOverPanel;

	private void Start()
	{
		if (gameOverPanel != null)
		{
			gameOverPanel.SetActive(false); // đảm bảo ẩn lúc đầu
		}
	}

	private void OnEnable()
	{
		if (playerHealth != null)
		{
			playerHealth.OnDied += ShowGameOver;
		}
	}

	private void OnDisable()
	{
		if (playerHealth != null)
		{
			playerHealth.OnDied -= ShowGameOver;
		}
	}

	private void ShowGameOver()
	{
		if (gameOverPanel != null)
		{
			gameOverPanel.SetActive(true);
		}
	}
}
