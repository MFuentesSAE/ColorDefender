using UnityEngine;

public interface IPooled
{
	public void OnInstantiate();
	public void OnGetFromPool();
	public void OnReturnToPool();
}
