using UnityEngine;

public class HealthAudio : MonoBehaviour
{
	public PlayerHealth playerHealth;
	public AudioSource audioSource;
	public AudioClip damageClip;
	public AudioClip deathClip;

	private void OnEnable()
	{
		if (playerHealth != null)
		{
			playerHealth.OnHealthChanged += HandleHealthChanged;
			playerHealth.OnDied += HandleDied;
		}
	}

	private void OnDisable()
	{
		if (playerHealth != null)
		{
			playerHealth.OnHealthChanged -= HandleHealthChanged;
			playerHealth.OnDied -= HandleDied;
		}
	}

	private void HandleHealthChanged(int current, int max)
	{
		// Phát tiếng bị đánh (trừ máu)
		if (audioSource != null && damageClip != null)
		{
			audioSource.PlayOneShot(damageClip);
		}
	}

	private void HandleDied()
	{
		// Phát tiếng chết
		if (audioSource != null && deathClip != null)
		{
			audioSource.PlayOneShot(deathClip);
		}
	}
}
