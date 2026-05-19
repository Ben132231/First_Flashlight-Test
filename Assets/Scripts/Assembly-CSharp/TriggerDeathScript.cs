using GorillaLocomotion;
using UnityEngine;

public class TriggerDeathScript : MonoBehaviour
{
	public Player PlayerLoc;

	public Rigidbody PlayerRB;

	public AudioSource audioSource;

	public float TimeUntilCloseGame = 3f;

	public bool isDead;

	public void PlayDeath(bool InstaDeath)
	{
		if (InstaDeath)
		{
			CloseGame();
			return;
		}
		isDead = true;
		PlayerLoc.enabled = false;
		PlayerRB.mass = 0.1f;
		PlayerRB.useGravity = false;
		PlayerRB.drag = 999f;
		audioSource.Play();
		Invoke("CloseGame", TimeUntilCloseGame);
	}

	private void CloseGame()
	{
		Application.Quit();
	}
}
