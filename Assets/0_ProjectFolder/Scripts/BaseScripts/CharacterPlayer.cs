using System.Collections.Generic;
using UnityEngine;

public class CharacterPlayer : Character
{
    [SerializeField] private Transform shootTransform, muzzleTransform;

    [SerializeField] private float shootForce = 5;

    [SerializeField]
    private List<Renderer> emmisionFeedbackRenderers = new List<Renderer>();

    [SerializeField]
    private Color color;

	[SerializeField]
    SoundManager weaponSoundManager, voicesSoundManager;

    private Transform lastRotationTarget;

    private const string SHOOT = "Shoot";
	private const float FREEZE_DURATION = 0.1f;
	private const float VIGNETTE_INTENSITY = 0.5f;
	private const int FOV_TIME = 1;
	private const string EMMISION = "_EmissionColor";
	[SerializeField] 
    private float fireRate = 0.25f;

    private float lastFireRate = 0;
    private bool rotationFlag = false;
    private bool blockInput = false;

	protected override void Start()
	{
		base.Start();
		MaterialFeedback(EColorType.Red);
	}

	public void Shoot(Vector3 point, EColorType projectileColor, Transform shootPivot)
    {
        if (Time.time <= lastFireRate || blockInput)
        {
            return;
        }

        if (lastRotationTarget == null || lastRotationTarget != shootPivot)
        {
            if (rotationFlag)
            {
                return;
            }
            
            rotationFlag = true;
            RotateCharacter(point, () =>
            {
				ShootProjectile(projectileColor);
                lastRotationTarget = shootPivot;
                rotationFlag = false;
            });
            return;
        }

		ShootProjectile(projectileColor);

	}

    private void ShootProjectile(EColorType projectileColor)
    {
        //Crear el proyectil
        //Projectile projectile = Instantiate(gameManager.projectilePrefab, shootTransform.position,shootTransform.rotation);
        GameObjectPool projPool = PoolManager.instance.poolProjectile;
        GameObject projGO = projPool.GetGameObjectFromPool(shootTransform.position, shootTransform.rotation);
        Projectile projectile = projGO.GetComponent<Projectile>();

		GameObjectPool muzzlePool = PoolManager.instance.poolMuzzleFlash;
		GameObject muzzleFlash = muzzlePool.GetGameObjectFromPool(muzzleTransform.position, shootTransform.rotation);
        MuzzleFlash muzzleComponent = muzzleFlash.GetComponent<MuzzleFlash>();

		Color color = gameManager.GetColor(projectileColor);

        muzzleComponent?.SetPartcileColor(color);

		//Dispar el proyectil
		projectile?.Shoot(shootForce, projectileColor);

        weaponSoundManager?.PlayRandomSound(true);
		animator?.SetTrigger(SHOOT);
		lastFireRate = Time.time + fireRate;
		cameraManager?.ShakeCamera();
		MaterialFeedback(projectileColor);
	}

    private void MaterialFeedback(EColorType colorType)
    {
        if(gameManager == null)
        {
            return;
        }

        color = (gameManager.GetColor(colorType) * 150);

        for(int i = 0; i < emmisionFeedbackRenderers.Count; i++)
        {
            emmisionFeedbackRenderers[i].material.SetColor(EMMISION, color);
		}
    }

    protected override void DeathBehavior()
    {
        voicesSoundManager?.PlaySound(DEATH_SFX);
		blockInput = true;
        base.DeathBehavior();
        timeManager?.FreezeFame(FREEZE_DURATION);
        postProcessManager?.TweenVignette(VIGNETTE_INTENSITY);
        cameraManager?.TweenFOV(FOV_TIME);
        gameManager?.EndGame();
    }

}