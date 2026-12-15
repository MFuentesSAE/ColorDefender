using DG.Tweening;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class DamagableProp : MonoBehaviour, IDamagable
{
	[SerializeField]
	protected Renderer renderer;

	[SerializeField]
	protected Collider hitbox;

	public EColorType colorType;

	public GameManager gameManager
	{
		get
		{
			if(_gameManager == null)
			{
				_gameManager = GameManager.instance;
			}

			return _gameManager;
		}

		protected set
		{
			if(gameManager != null)
			{
				return;
			}
			_gameManager = value;
		}
	}

	protected GameManager _gameManager;


	protected const string FRESNEL = "_FresnelColor";
	protected const string ALPHA = "_Alpha";

	protected void Start()
    {
		gameManager = GameManager.instance;
		hitbox.isTrigger = true;
	}

	public void SetPropColor()
	{
		if(gameManager == null)
		{
			return;
		}

		hitbox.enabled = true;
		colorType = gameManager.SetRandomColorToRenderer(renderer, FRESNEL);
	}

	protected virtual bool KillProp(EColorType attackerColor)
	{
		if(attackerColor != colorType)
		{
			return false;
		}

		hitbox.enabled = false;
		gameObject.SetActive(false);
		return true;
	}

	public virtual void ToggleVanish(bool reveal, float time = 0.2f)
	{
		float targetValue = reveal ? 0 : 1;
		renderer.material.DOFloat(targetValue, ALPHA, time);

	}

	bool IDamagable.TakeDamage(EColorType attackerColor)
	{
		return KillProp(attackerColor);
	}
}
