using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.ParticleSystem;

public class MuzzleFlash : MonoBehaviour, IPooled
{

    [SerializeField]
    private List <ParticleSystem> particle;

    private List<MainModule> mainModule = new List<MainModule>();
    private const float MODIFIER = 0.5f;

    void Initialize()
    {
		for (int i = 0; i < particle.Count; i++)
		{
			MainModule m = particle[i].main;
			mainModule.Add(m);
		}
	}

    public void SetPartcileColor(Color color)
    {

        Color color2 = new Color(color.r * MODIFIER, color.g * MODIFIER, color.b * MODIFIER);

		for (int i = 0; i < mainModule.Count; i++)
		{
			MainModule m = mainModule[i];
			m.startColor = new MinMaxGradient(color, color2);

		}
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
