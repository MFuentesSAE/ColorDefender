using System;
using System.Collections; //importar para usar corutinas
using UnityEngine;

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

		/*if (gameManager == null)
        {
            gameManager = GameManager.instance; 
        }*/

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
		CharacterEnemy enemy = other.GetComponent<CharacterEnemy>();
		bool enemyKilled = false;

		if (enemy != null)
		{
			enemyKilled = enemy.Kill(colorType);
		}

		GameObjectPool pool = enemyKilled ? impactPool : shockwavePool;
		pool?.GetGameObjectFromPool(other.ClosestPoint(transform.position), Quaternion.identity);


		//Destroy(gameObject);
		gameObject.SetActive(false);
	}

	IEnumerator LifeTimeRoutine()
	{
		yield return new WaitForSeconds(LIFETIME);
		//Destroy(gameObject);
		gameObject.SetActive(false);
	}

	void IPooled.OnInstantiate()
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
