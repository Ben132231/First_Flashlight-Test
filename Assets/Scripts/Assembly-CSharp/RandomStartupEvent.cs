using UnityEngine;

public class RandomStartupEvent : MonoBehaviour
{
	[Header("Random Startup Number")]
	[SerializeField]
	private int RandomNumber;

	[Header("Stuff")]
	public Light FlashLight;

	private void Start()
	{
		RandomNumber = Random.Range(0, 45);
		if (RandomNumber == 6)
		{
			FlashLight.color = Color.green;
		}
	}
}
