using DG.Tweening;
using UnityEngine;

public class DamagablePropShield : DamagableProp
{
	private Sequence killPropSequence;
	private const float DAMAGE_SCALE = 4f;
	private const float DAMAGE_TWEEN_TIME = 0.1f;

	protected override bool KillProp(EColorType attackerColor)
	{
		if (attackerColor != colorType)
		{
			return false;
		}

		hitbox.enabled = false;
		killPropSequence?.Kill();


		killPropSequence = DOTween.Sequence();
		killPropSequence.Append(transform.DOScale(DAMAGE_SCALE, DAMAGE_TWEEN_TIME));
		killPropSequence.JoinCallback(() => ToggleVanish(true));

		return true;
	}
}
