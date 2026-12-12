using DG.Tweening;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    private Camera mainCamera;
    private const float dramaticFOV = 45;
    public static CameraManager instance;
    private Tween shakeTween, fovTween;

    void Awake()
    {
        mainCamera = Camera.main;
        instance = this;
    }

    public void ShakeCamera(float intensity = 0.25f, float duration = 0.25f)
    {
        shakeTween?.Kill(true);
        shakeTween = mainCamera.transform.DOShakePosition(duration, intensity);
    }

    public void TweenFOV(float duration, bool realtime = false, float targetFOV = dramaticFOV)
    {
        fovTween = mainCamera.DOFieldOfView(targetFOV, duration).SetUpdate(realtime);   
    }
}