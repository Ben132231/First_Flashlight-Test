using UnityEngine;

public class HandRotateSphere : MonoBehaviour
{
	public TriggerDeathScript triggerDeathScript;

	public Transform PlayerHand;

	public Transform PlayerHandSphere;

	private void Update()
	{
		if (!triggerDeathScript.isDead)
		{
			PlayerHand.rotation = PlayerHandSphere.rotation;
		}
	}
}
