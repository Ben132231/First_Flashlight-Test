using UnityEngine;

public class EnableGlitchnessManager : MonoBehaviour
{
	public GlitchnessManager GlitchnessManagerScript;

	public GameObject EyesImageObject;

	public AudioSource AudioSour;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "PlayerHand")
		{
			AudioSour.Play();
			GlitchnessManagerScript.StartGlitchness = true;
			EyesImageObject.SetActive(value: false);
			base.gameObject.SetActive(value: false);
		}
	}
}
