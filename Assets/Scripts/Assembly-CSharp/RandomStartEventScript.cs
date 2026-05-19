using UnityEngine;

public class RandomStartEventScript : MonoBehaviour
{
	private AudioSource windSound;

	public GameObject RandomLight;

	public int RngEvent;

	private void Start()
	{
		RngEvent = Random.Range(0, 30);
		TriggerEvent();
		windSound = GetComponent<AudioSource>();
	}

	private void Update()
	{
	}

	private void TriggerEvent()
	{
		_ = RngEvent;
		if (RngEvent >= 1 && RngEvent <= 10)
		{
			RandomLight.SetActive(value: true);
		}
		if (RngEvent >= 13 && RngEvent <= 18)
		{
			windSound.Play();
		}
	}
}
