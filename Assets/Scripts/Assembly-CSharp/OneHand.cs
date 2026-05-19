using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class OneHand : MonoBehaviour
{
	[Header("Button Combo Stuff")]
	private float timeBeforeCheatEnds;

	public float maxTimeBeforeCodeEnds = 10f;

	private bool cheatStarted;

	private bool aPressed;

	private bool bPressed;

	private bool aPressedTwo;

	private bool bPressedTwo;

	private bool activeOneHand;

	private bool deactiveOneHand;

	[Header("GameObjects")]
	private GameObject SphereHand;

	public GameObject SelfHand;

	public Transform PutHandHere;

	[Header("Inputs")]
	public XRController rightHand;

	public InputHelpers.Button button;

	public InputHelpers.Button button2;

	private void Start()
	{
		SphereHand = GameObject.FindGameObjectWithTag("SphereHand");
	}

	private void Update()
	{
		OneHandCombo();
		DeactiveOneHandCombo();
	}

	private void OneHandCombo()
	{
		rightHand.inputDevice.IsPressed(button, out var isPressed);
		rightHand.inputDevice.IsPressed(button2, out var isPressed2);
		if (timeBeforeCheatEnds <= 0f)
		{
			cheatStarted = false;
			aPressed = false;
			bPressed = false;
			aPressedTwo = false;
			bPressedTwo = false;
		}
		if (cheatStarted)
		{
			timeBeforeCheatEnds -= Time.deltaTime;
		}
		if (isPressed)
		{
			timeBeforeCheatEnds = maxTimeBeforeCodeEnds;
			cheatStarted = true;
			aPressed = true;
			Debug.Log("Start OnHand combo");
		}
		if (isPressed2 && aPressed)
		{
			timeBeforeCheatEnds = maxTimeBeforeCodeEnds;
			bPressed = true;
		}
		if (isPressed && bPressed)
		{
			timeBeforeCheatEnds = maxTimeBeforeCodeEnds;
			aPressedTwo = true;
		}
		if (isPressed2 && aPressedTwo)
		{
			activeOneHand = true;
		}
		if (activeOneHand)
		{
			SphereHand.SetActive(value: false);
			SelfHand.SetActive(value: false);
			SelfHand.transform.position = PutHandHere.position;
			aPressed = false;
			bPressed = false;
			aPressedTwo = false;
			bPressedTwo = false;
			activeOneHand = false;
			Debug.Log("Now one handed");
		}
	}

	private void DeactiveOneHandCombo()
	{
		rightHand.inputDevice.IsPressed(button, out var isPressed);
		rightHand.inputDevice.IsPressed(button2, out var isPressed2);
		if (timeBeforeCheatEnds <= 0f)
		{
			cheatStarted = false;
			aPressed = false;
			bPressed = false;
			aPressedTwo = false;
			bPressedTwo = false;
		}
		if (cheatStarted)
		{
			timeBeforeCheatEnds -= Time.deltaTime;
		}
		if (isPressed2)
		{
			timeBeforeCheatEnds = maxTimeBeforeCodeEnds;
			cheatStarted = true;
			bPressed = true;
			Debug.Log("Start Deactive OnHand combo");
		}
		if (isPressed && bPressed)
		{
			timeBeforeCheatEnds = maxTimeBeforeCodeEnds;
			aPressed = true;
		}
		if (isPressed2 && aPressed)
		{
			timeBeforeCheatEnds = maxTimeBeforeCodeEnds;
			bPressedTwo = true;
		}
		if (isPressed && bPressedTwo)
		{
			deactiveOneHand = true;
		}
		if (deactiveOneHand)
		{
			SphereHand.SetActive(value: true);
			SelfHand.SetActive(value: true);
			aPressed = false;
			bPressed = false;
			aPressedTwo = false;
			bPressedTwo = false;
			deactiveOneHand = false;
			Debug.Log("No longer one hand");
		}
	}
}
