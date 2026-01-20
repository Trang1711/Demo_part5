using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class HealthChangedEvent : UnityEvent<int, int> { }

public class PlayerHealthUnityEvent : MonoBehaviour
{
	public int maxHealth = 100;
	public int currentHealth;

	public HealthChangedEvent onHealthChanged;
	public UnityEvent onDied;

	private void Start()
	{
		currentHealth = maxHealth;
		onHealthChanged?.Invoke(currentHealth, maxHealth);
	}

	public void TakeDamage(int amount)
	{
		if (currentHealth <= 0) return;

		currentHealth = Mathf.Max(currentHealth - amount, 0);
		onHealthChanged?.Invoke(currentHealth, maxHealth);

		if (currentHealth <= 0)
		{
			onDied?.Invoke();
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.H))
		{
			TakeDamage(10);
		}
	}
}
