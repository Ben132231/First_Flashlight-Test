using UnityEngine;

public class CloseGameScript : MonoBehaviour
{
	private AudioSource CrashSound;

	private void Start()
	{
		CrashSound = GetComponent<AudioSource>();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "PlayerBody")
		{
			CrashSound.Play();
			Invoke("CloseGame", 3f);
		}
	}

	private void CloseGame()
	{
		Application.Quit();
	}
}
