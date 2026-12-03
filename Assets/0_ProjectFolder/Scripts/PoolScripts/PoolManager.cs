using UnityEngine;

public class PoolManager : MonoBehaviour
{
    public static PoolManager instance;
    public GameObjectPool poolEnemy, poolProjectile, poolMuzzleFlash, poolShockwave, poolImpact;

    private void Awake()
    {
        instance = this;
    }
}
