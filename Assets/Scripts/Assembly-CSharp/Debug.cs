using UnityEngine;

public class Debug : MonoBehaviour
{
	public void LightMapUp()
	{
		RenderSettings.ambientSkyColor = Color.white;
	}

	public void ResetLighting()
	{
		RenderSettings.ambientSkyColor = Color.black;
	}
}
