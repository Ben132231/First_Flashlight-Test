using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class OneHand : MonoBehaviour
{
	private bool Toggle;

	[Header("GameObjects")]
	public GameObject SphereHand;

	public GameObject ControllerHand;

	public GameObject FlashLightObject;

	public GameObject HeadLampObject;

	public Transform TargetPosition;

	[Header("Inputs")]
	public XRController rightHand;

	public InputHelpers.Button button;

	public InputHelpers.Button button2;

	private void Start()
	{
	}

	private void Update()
	{
		OneHandCombo();
	}

	private void OneHandCombo()
	{
		rightHand.inputDevice.IsPressed(button, out var isPressed);
		rightHand.inputDevice.IsPressed(button2, out var isPressed2);
		if (isPressed && isPressed2 && !Toggle)
		{
			FlashLightObject.SetActive(value: false);
			SphereHand.SetActive(value: false);
			ControllerHand.SetActive(value: false);
			ControllerHand.transform.position = TargetPosition.position;
			HeadLampObject.SetActive(value: true);
			Toggle = true;
		}
		if (isPressed && isPressed2 && Toggle)
		{
			SphereHand.SetActive(value: true);
			ControllerHand.SetActive(value: true);
			FlashLightObject.SetActive(value: true);
			HeadLampObject.SetActive(value: false);
			Toggle = false;
		}
	}
}
