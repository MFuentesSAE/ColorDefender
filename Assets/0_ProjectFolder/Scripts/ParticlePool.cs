using UnityEngine;


public class ParticlePool : MonoBehaviour, IPooled
{
    private GameObjectPool _pool;

    public void OnParticleSystemStopped()
    {
        _pool?.ReturnObjectToPool(gameObject, null);
    }
    
    void IPooled.OnInstantiate(GameObjectPool pool)
    {
        _pool = pool;
    }

    void IPooled.OnGetFromPool()
    {
       
    }

    void IPooled.OnReturnToPool()
    {
        
    }
}