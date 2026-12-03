using UnityEngine;

public class CameraManager : MonoBehaviour
{
	private Camera mainCamera;
	public static CameraManager instance;

	void Awake()
	{
		mainCamera = Camera.main;
		instance = this;

	}

	// Update is called once per frame
	void Update()
	{

	}
}

