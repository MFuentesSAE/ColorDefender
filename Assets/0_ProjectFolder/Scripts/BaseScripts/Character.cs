using UnityEngine;
using DG.Tweening;
using System;
public class Character : MonoBehaviour
{
    [SerializeField] 
    protected Hp hp;
    
    [SerializeField]
    protected Animator animator;
    
    [SerializeField]
    protected Renderer meshRenderer;
    
    [SerializeField] 
    protected Collider hitbox;

    protected Tween rotTween;
    protected float tweenTime = 0.2f;
    protected const string IDLE = "Idle";
    protected const string DIE = "Die";
    protected const string DEATH_SFX = "Death";
    protected GameManager gameManager;
    protected CameraManager cameraManager;
    protected TimeManager timeManager;
    protected PostProcessManager postProcessManager;

    protected virtual void Start()
    {
        gameManager = GameManager.instance;
		cameraManager = CameraManager.instance;
        timeManager = TimeManager.instance;
		postProcessManager = PostProcessManager.instance;
		hp.onDeathEvent.AddListener(DeathBehavior);
    }

    public virtual void RotateCharacter(Vector3 point, Action endRotationCallback = null)
    {
        Vector3 dir = point - transform.position;
        rotTween?.Kill();
        rotTween = transform.DOLookAt(dir, tweenTime).OnComplete(()=>endRotationCallback?.Invoke());
    }

    public virtual void Kill()
    {
        hp?.InstaKill();
    }

    protected virtual void DeathBehavior()
    {
        hitbox.enabled = false;
        animator?.SetTrigger(DIE);
    }
}
