using UnityEngine;
using System;
using System.Collections.Generic; //librería para usar las Listas
using System.Linq;
using UnityEngine.Rendering;
using DG.Tweening;// Filtros de búsqueda para lista.

public class GameObjectPool : MonoBehaviour
{
    //el prefab del objeto a "poolear"
    public GameObject gameObjectToPool;

    //La lista que sirve de pool para guardar los objetos.
    private List<GameObject> pool = new List<GameObject>();

    //El tamaño inicial del pool.
    public int poolDefaultSize = 10;


    void Start()
    {
        //inicializar el pool
        for (int i = 0; i < poolDefaultSize; i++)
        {
            InstancePoolObject();
        }
    }

    private GameObject InstancePoolObject()
    {
        //Crear el objeto en la escena
        GameObject newGameobject = Instantiate(gameObjectToPool);

        //Añadir el objeto al pool/lista
        pool.Add(newGameobject);

        IPooled pooled = GetInterface(newGameobject);
        pooled?.OnInstantiate(this);

        newGameobject.SetActive(false);
        return newGameobject;

    }

    public GameObject GetGameObjectFromPool()
    {
        //Buscar el primer objeto que esté desactivado
        GameObject target = pool.FirstOrDefault(gameObject => !gameObject.activeSelf);

        //Si no hay objetos apagados en el pool, crear y añadir uno
        if(target == null)
        {
            target = InstancePoolObject();
        }

		IPooled pooled = GetInterface(target);
		target.SetActive(true);
		pooled?.OnGetFromPool();
        return target;
    }

    //Función sobrecargada GetGameObjectFromPool que permite iondicar la po´sición y rotación
    public GameObject GetGameObjectFromPool(Vector3 postion, Quaternion rotation)
    {
        GameObject target = GetGameObjectFromPool();
        target.transform.position = postion;
        target.transform.rotation = rotation;
        return target;
    }

    public void ReturnObjectToPool(GameObject gameObject, Action callback = null)
    {
        gameObject.SetActive(true);
        callback?.Invoke();
    }

    public void ReturnObjectToPoolDelay(GameObject gameObject, float delay, Action callback = null)
    {
        Tween delayedReturn = DOVirtual.DelayedCall(delay, ()=> ReturnObjectToPool(gameObject, callback));
    }


	private IPooled GetInterface(GameObject poolObject)
    {
		IPooled pooled = poolObject.GetComponent<IPooled>();
        return pooled;
	}




}
