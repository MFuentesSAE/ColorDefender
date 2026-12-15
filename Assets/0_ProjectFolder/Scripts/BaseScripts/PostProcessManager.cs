using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class PostProcessManager : MonoBehaviour
{

	[SerializeField]
	private Volume postProcessVolume;
	private Vignette vignette;
	private Tween vignetteTween;

	private const float DEFAULT_TWEEN_TIME = 0.5f;
	public static PostProcessManager instance;

	private void Awake()
	{
		instance = this;
	}

	void Start()
	{
		postProcessVolume.profile.TryGet(out vignette);
	}

	public void TweenVignette(float targetValue = 0.5f, bool realtime = true, float tweenTime = DEFAULT_TWEEN_TIME)
	{
		vignetteTween?.Kill();
		vignetteTween = DOTween.To(()=> vignette.intensity.value, x => vignette.intensity.value = x, targetValue, tweenTime)
			.SetUpdate(realtime);
	}
}
