using UnityEngine;

public class GameOverUnityEvent : MonoBehaviour
{
	public GameObject gameOverPanel;

	public void ShowGameOver()
	{
		gameOverPanel.SetActive(true);
	}
}
