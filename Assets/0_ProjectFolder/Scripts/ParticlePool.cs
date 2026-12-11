using UnityEngine;


public class ParticlePool : MonoBehaviour, IPooled
{
    private GameObjectPool _pool;

    [SerializeField]
    private SoundManager soundManager;

    public void OnParticleSystemStopped()
    {
        _pool?.ReturnObjectToPool(gameObject, null);
    }
    
    void IPooled.OnInstantiate(GameObjectPool pool)
    {
        _pool = pool;
        soundManager?.Initialize();

	}

    void IPooled.OnGetFromPool()
    {
		soundManager?.PlayRandomSound(true);
	}

    void IPooled.OnReturnToPool()
    {
        
    }
}