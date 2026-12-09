using DG.Tweening;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
	private Camera mainCamera;
	public static CameraManager instance;
	private Tween shakeTween;

	void Awake()
	{
		mainCamera = Camera.main;
		instance = this;

	}

	public void ShakeCamera(float intensity = 0.25f, float duaration = 0.25f)
	{
		shakeTween?.Kill(true);
		shakeTween = mainCamera.transform.DOShakePosition(duaration, intensity);
	}
}

