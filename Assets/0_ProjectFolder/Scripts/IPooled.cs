using UnityEngine;

public interface IPooled
{
	public void OnInstantiate(GameObjectPool pool);
	public void OnGetFromPool();
	public void OnReturnToPool();
}
