using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
	[Header("Thiết lập máu")]
	public int maxHealth = 100;
	public int currentHealth;

	// Sự kiện C# event
	// Thông báo mỗi khi máu thay đổi: (current, max)
	public event Action<int, int> OnHealthChanged;

	// Thông báo khi chết
	public event Action OnDied;

	private void Awake()
	{
		currentHealth = maxHealth;

		// Thông báo cho observer lần đầu để UI hiển thị đúng
		OnHealthChanged?.Invoke(currentHealth, maxHealth);
	}

	public void TakeDamage(int amount)
	{
		if (currentHealth <= 0) return; // chết rồi thì thôi

		currentHealth = Mathf.Max(currentHealth - amount, 0);
		Debug.Log($"Player took {amount} damage. Current health = {currentHealth}");

		// Gọi event máu thay đổi
		OnHealthChanged?.Invoke(currentHealth, maxHealth);

		// Nếu đã hết máu → gọi event chết
		if (currentHealth <= 0)
		{
			Debug.Log("Player died");
			OnDied?.Invoke();
		}
	}

	public void Heal(int amount)
	{
		if (currentHealth <= 0) return; // chết rồi thì không heal

		currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
		OnHealthChanged?.Invoke(currentHealth, maxHealth);
	}

	// Test nhanh: H = mất máu, J = hồi máu
	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.H))
		{
			TakeDamage(10);
		}

		if (Input.GetKeyDown(KeyCode.J))
		{
			Heal(10);
		}
	}
}
