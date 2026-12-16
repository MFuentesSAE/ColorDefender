using DG.Tweening;
using System;
using System.Globalization;
using Unity.Collections;
using UnityEngine;

public class ShootButton : MonoBehaviour
{
    [SerializeField]
    private EColorType colorType;
    
    [SerializeField]
    private SpriteRenderer spriteRenderer;

    [SerializeField] 
    private Transform pivot;
    
    private CharacterPlayer player;
    private GameManager gameManager;

    private Tween glowTeen;
	private const float GLOW_REGULAR = 1;
	private const float GLOW_ACTIVE = 5.5f;
    private const float GLOW_TIME = 0.15f;
    private const string GLOW = "_GlowIntensity";

	private void Start()
    {
        gameManager = GameManager.instance;

        if (gameManager == null)
        {
            return;
        }
        
        player = gameManager.player;
        spriteRenderer.color = gameManager.GetColor(colorType);
        gameManager.shootButtonList?.Add(this);
    }

    private void OnMouseDown()
    {
        player.Shoot(transform.position, colorType, pivot);
        gameManager?.SetShootButtonFeedbacks(this);
	}

    public void ToggleButtonFeedback(bool active)
    {
		float intensity = active ? GLOW_ACTIVE : GLOW_REGULAR;
        glowTeen?.Kill();
        glowTeen = spriteRenderer.material.DOFloat(intensity, GLOW, GLOW_TIME);
	}
}
