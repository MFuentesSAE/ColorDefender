using UnityEngine;
using DG.Tweening;
using Random = UnityEngine.Random;

public class CharacterEnemy : Character, IPooled, IDamagable
{
    public EColorType colorType;
    public GameObject explosionFX;

    private GameObjectPool impactPool;
    private Tweener moveTween, vanishTween;
    private Vector3 attackPoint;
    private float vanishTime = 0.5f, vanishDelay = 1f;
    private float minPitch = 1.5f, maxPitch = 1.75f;

    [Range(0, 1)]
    private float shieldActivationChance = 0.5f;

    [SerializeField]
    private DamagablePropShield shield;

	[SerializeField] 
    private SoundManager soundManagerAttack, soundManagerGrunt, soundManagerVoices;

    private const string MOVE = "Move";
    private const string MOVE_TIME = "MoveTime";
    private const string ATTACK = "Attack";
    private const string SPAWN = "Spawn";
    private const string FRESNEL = "_FresnelColor";
    private const string ALPHA = "_Alpha";

    public bool Kill(EColorType attackerColor)
    {
        if (colorType == attackerColor)
        {
            base.Kill();
            gameManager.AddScore();
            return true;
        }

        return false;
    }

    private void SetRandomColor()
    {
        if(gameManager == null)
        {
            return;
        }

		colorType = gameManager.SetRandomColorToRenderer(meshRenderer, FRESNEL);
	}

    public void Attack()
    {
        impactPool?.GetGameObjectFromPool(attackPoint, Quaternion.identity);
        soundManagerAttack?.PlayRandomSound();
        gameManager.player.Kill();
    }

    private void StopMovement(string animTrigger = IDLE)
    {
        moveTween?.Kill();
        animator?.SetTrigger(animTrigger);
    }

    private void SetShield()
    {
		shield.gameObject.SetActive(false);

        if(gameManager == null)
        {
            return;
        }

        if (gameManager.OverDifficultyThreshold())
        {
            float rando = Random.Range(0f, 1f);

            if (rando <= shieldActivationChance)
            {
                shield.gameObject.SetActive(true);
                shield.ToggleVanish(false, 0);
                shield.SetPropColor();
            }
        }
	}

    protected override void DeathBehavior()
    {
        base.DeathBehavior();
        soundManagerGrunt?.PlayRandomSound(true, minPitch, maxPitch);
        StopMovement(DIE);
        Vanish();
    }

    public void Move(float moveTime)
    {
        SetRandomColor();
        animator?.SetTrigger(MOVE);
        animator?.SetFloat(MOVE_TIME, moveTime);
        moveTween?.Kill();
        moveTween = transform.DOMove(gameManager.player.transform.position, moveTime);
    }

    void OnTriggerEnter(Collider other)
    {
        CharacterPlayer characterPlayer = other.gameObject.GetComponent<CharacterPlayer>();

        attackPoint = other.ClosestPoint(transform.position);
        if (characterPlayer != null)
        {
            animator?.SetTrigger(ATTACK);
        }
    }

    void Vanish()
    {
        vanishTween?.Kill();
        vanishTween = meshRenderer.material.DOFloat(0, ALPHA, vanishTime)
            .SetDelay(vanishDelay)
            .OnComplete(() => gameObject.SetActive(false));
    }

    void IPooled.OnInstantiate(GameObjectPool pool)
    {
        if (gameManager == null)
        {
            gameManager = GameManager.instance;
        }

        impactPool = PoolManager.instance.poolImpact;
        soundManagerVoices.Initialize();
        soundManagerAttack.Initialize();
        soundManagerGrunt.Initialize();
    }

    void IPooled.OnGetFromPool()
    {
        gameManager.onGameOverEvent += () => StopMovement();
        explosionFX?.SetActive(false);
        meshRenderer.enabled = true;
        meshRenderer.material.SetFloat(ALPHA, 1);
        hitbox.enabled = true;
		soundManagerVoices?.PlayRandomPitch(SPAWN);

        SetShield();
	}

    void IPooled.OnReturnToPool()
    {
        gameManager.onGameOverEvent -= () => StopMovement();
    }

	bool IDamagable.TakeDamage(EColorType attackerColor)
	{
        return Kill(attackerColor);
	}
}