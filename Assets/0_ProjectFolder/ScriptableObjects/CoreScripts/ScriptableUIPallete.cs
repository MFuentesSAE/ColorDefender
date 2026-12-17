using UnityEngine;

[CreateAssetMenu(fileName = "UIPalette", menuName = "ColorPalette/UIPalette")]
public class ScriptableUIPallete : ScriptableObject
{
	public Color[] colorPalllete
	{
		get
		{
			return _colorPalllete;
		}

		private set
		{
			_colorPalllete = value;
		}
	}

	[SerializeField]
	private Color[] _colorPalllete;
}
