using UnityEngine;
using DG.Tweening;
using Random = UnityEngine.Random;

public class CharacterEnemy : Character, IPooled
{
    public EColorType colorType;
    public GameObject explosionFX;

    private GameObjectPool impactPool;
    private Tweener moveTween, vanishTween;
    private Vector3 attackPoint;
    private float vanishTime = 0.5f, vanishDelay = 1f;
    private float minPitch = 1.5f, maxPitch = 1.75f;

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
        EColorType randomColor = (EColorType)Random.Range(0, System.Enum.GetValues(typeof(EColorType)).Length);
        colorType = randomColor;
        Color color = gameManager.GetColor(colorType);
        meshRenderer.material?.SetColor(FRESNEL, color);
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
        soundManagerVoices?.PlayRandomPitch(SPAWN);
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
    }

    void IPooled.OnReturnToPool()
    {
        gameManager.onGameOverEvent -= () => StopMovement();
    }
}