using System;
using System.Collections; //importar para usar corutinas
using UnityEngine;
using DG.Tweening;

public class Projectile : MonoBehaviour, IPooled
{
	[SerializeField]
	private Rigidbody rb;

	[SerializeField]
	private Renderer renderer;

	private const float LIFETIME = 3;
	private Coroutine lifetimeRoutine;
	private EColorType colorType;
	private GameManager gameManager;

	private GameObjectPool shockwavePool, impactPool;
	private Tween punchTween;
	private float punchTime = 0.25f;
	private float punchScale = 1.15f;

	void Initialize()
	{
		rb.useGravity = false;

		if (gameManager == null)
		{
			gameManager = GameManager.instance;
		}

		if (shockwavePool == null)
		{
			shockwavePool = PoolManager.instance.poolShockwave;
		}

		if (impactPool == null)
		{
			impactPool = PoolManager.instance.poolImpact;
		}

	}

	public void Shoot(float force, EColorType colorType)
	{
		rb.linearVelocity = Vector3.zero;

		ShootFX();
		
		this.colorType = colorType;
		Color color = gameManager.GetColor(colorType);
		renderer.material?.SetColor("_FresnelColor", color);

		if (lifetimeRoutine != null)
		{
			StopCoroutine(lifetimeRoutine);
		}

		rb.AddForce(transform.forward * force, ForceMode.Impulse);
		lifetimeRoutine = StartCoroutine(LifeTimeRoutine());
	}

	private void OnTriggerEnter(Collider other)
	{
		Debug.Log("ProjectileCollidedWith: " + other.gameObject.name);
		IDamagable damagable = other.GetComponent<IDamagable>();
		bool enemyKilled = false;

		if (damagable != null)
		{
			enemyKilled = damagable.TakeDamage(colorType);
		}


		GameObjectPool pool = enemyKilled ? impactPool : shockwavePool;
		pool?.GetGameObjectFromPool(other.ClosestPoint(transform.position), Quaternion.identity);


		//Destroy(gameObject);
		gameObject.SetActive(false);
	}

	private void ShootFX()
	{
		Vector3 targetScale = new Vector3(punchScale, punchScale, punchScale);
		punchTween?.Kill();
		punchTween = transform.DOPunchScale(targetScale, punchTime).SetEase(Ease.Linear);
	}

	IEnumerator LifeTimeRoutine()
	{
		yield return new WaitForSeconds(LIFETIME);
		//Destroy(gameObject);
		gameObject.SetActive(false);
	}

	void IPooled.OnInstantiate(GameObjectPool pool)
	{
		Initialize();
	}

	void IPooled.OnGetFromPool()
	{
		//
	}

	void IPooled.OnReturnToPool()
	{
		//
	}
}
