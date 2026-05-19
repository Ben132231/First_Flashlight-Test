using UnityEngine;

public class GlitchnessManager : MonoBehaviour
{
	public bool StartGlitchness;

	public AudioClip[] RandomGlitchAudioClips;

	private AudioSource audioSour;

	private float nextTime;

	private void Start()
	{
		audioSour = GetComponent<AudioSource>();
	}

	private void Update()
	{
		if (StartGlitchness && Time.time > nextTime)
		{
			audioSour.PlayOneShot(RandomGlitchAudioClips[Random.Range(0, RandomGlitchAudioClips.Length)]);
			nextTime = Time.time + Random.Range(45f, 300f);
		}
	}
}
