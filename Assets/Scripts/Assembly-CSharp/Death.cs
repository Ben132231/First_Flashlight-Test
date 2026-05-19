using UnityEngine;

public class Death : MonoBehaviour
{
	public TriggerDeathScript triggerDeathScriptVar;

	public bool DoInstaDeath;

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.tag == "PlayerHand")
		{
			triggerDeathScriptVar.PlayDeath(DoInstaDeath);
		}
	}
}
