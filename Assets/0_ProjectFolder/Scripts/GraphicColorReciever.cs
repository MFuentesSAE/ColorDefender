using UnityEngine;
using UnityEngine.UI;

public class GraphicColorReciever : MonoBehaviour
{

	[SerializeField]
	int colorIndex;

	[SerializeField]
	ScriptableUIPallete colorPallateAsset;

	//[SerializeField]
	Graphic graphic;

	private void OnValidate()
	{
		if(colorPallateAsset == null)
		{
			return;
		}

		if(graphic == null)
		{
			graphic = transform.GetComponent<Graphic>();
		}

		if(graphic == null)
		{
			return;
		}

		colorIndex = Mathf.Clamp(colorIndex, 0, colorPallateAsset.colorPalllete.Length-1);
		graphic.color = colorPallateAsset.colorPalllete[colorIndex];
	}
}
