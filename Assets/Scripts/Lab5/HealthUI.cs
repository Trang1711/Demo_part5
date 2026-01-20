using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
	[Header("Tham chiếu")]
	public PlayerHealth playerHealth; // Subject
	public Slider healthSlider;
	public Text healthText;

	private void OnEnable()
	{
		if (playerHealth != null)
		{
			// Đăng ký lắng nghe event
			playerHealth.OnHealthChanged += HandleHealthChanged;
			playerHealth.OnDied += HandleDied;
		}
	}

	private void OnDisable()
	{
		if (playerHealth != null)
		{
			// Hủy đăng ký khi object disable/destroy
			playerHealth.OnHealthChanged -= HandleHealthChanged;
			playerHealth.OnDied -= HandleDied;
		}
	}

	private void Start()
	{
		// Sync UI ban đầu cho chắc
		if (playerHealth != null)
		{
			HandleHealthChanged(playerHealth.currentHealth, playerHealth.maxHealth);
		}
	}

	private void HandleHealthChanged(int current, int max)
	{
		if (healthSlider != null)
		{
			healthSlider.maxValue = max;
			healthSlider.value = current;
		}

		if (healthText != null)
		{
			healthText.text = $"{current} / {max}";
		}
	}

	private void HandleDied()
	{
		if (healthText != null)
		{
			healthText.text = "DEAD";
		}
	}
}
