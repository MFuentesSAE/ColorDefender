using DG.Tweening;
using DG.Tweening.Core.Easing;
using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class LightFlicker : MonoBehaviour
{
	[SerializeField]
	private Light light;

	private Vector2 flickerRange = new Vector2(0.05f, 0.15f);
	private Vector2 waitRange = new Vector2(0.5f, 1.2f);
	private Vector2Int flickerRepeatRange = new Vector2Int(3, 5);

	private Coroutine flickerRoutine;

	private SoundManager soundManagerAmbience;
	private GameManager gameManager;
	private const string BUZZ = "LightBuzz";

	void Start()
	{
		gameManager = GameManager.instance;

		if (gameManager != null)
		{
			soundManagerAmbience = gameManager.soundManagerAmbience;
		}

		Flicker();
	}

	void Flicker()
	{
		if (flickerRoutine != null)
		{
			StopCoroutine(flickerRoutine);
		}

		flickerRoutine = StartCoroutine(FlickerRoutine());
	}

	private float GetRandomTimeInterval(Vector2 range)
	{
		return Random.Range(range.x, range.y);
	}

	IEnumerator FlickerRoutine(Action callback = null)
	{
		int flickers = Random.Range(flickerRepeatRange.x, flickerRepeatRange.y);
		for (int i = 0; i < flickers * 2; i++)
		{
			light.enabled = !light.enabled;

			if (light.enabled)
			{
				soundManagerAmbience?.PlaySound(BUZZ);
			}
			else
			{
				soundManagerAmbience?.StopSound(BUZZ);
			}
			
			yield return new WaitForSeconds(GetRandomTimeInterval(flickerRange));
		}

		yield return new WaitForSeconds(GetRandomTimeInterval(waitRange));
		flickerRoutine = StartCoroutine(FlickerRoutine());
	}
}
