using UnityEngine;
using UnityEngine.UI;

public class HealthUIUnityEvent : MonoBehaviour
{
	public Text healthText;

	public void UpdateHealth(int current, int max)
	{
		healthText.text = $"{current} / {max}";
	}

	public void ShowDeadText()
	{
		healthText.text = "DEAD";
	}
}
