using System.Collections;
using UnityEngine;

public class WeaponRangedRepeatingHandgun : WeaponRangedAbstract
{
	public override float WeaponRange => throw new System.NotImplementedException();

	public override AmmoTypes PlayerWeaponAmmoType => throw new System.NotImplementedException();

	public override bool LeavesBulletHole => throw new System.NotImplementedException();

	public override bool IsReloadingAnimationSingle => throw new System.NotImplementedException();

	public override PlayerWeaponNames WeaponName => throw new System.NotImplementedException();

	public override WeaponTypes WeaponType => throw new System.NotImplementedException();
	public override int NPCmagazineAmmoMax => 3;
	protected override float _waitForAmmoRefillNPC => 0;
	public override bool IsWeaponAuto => throw new System.NotImplementedException();

	public override float WeaponAttackSpeedRate => throw new System.NotImplementedException();

	public override float TimeBetweenAbilityToAttack => throw new System.NotImplementedException();

	protected override float _waitForAmmoRefillPlayer => throw new System.NotImplementedException();

	public override IEnumerator InspectWeaponAnimation()
	{
		throw new System.NotImplementedException();
	}
	protected override void InitializeWeaponRangedNPC()
	{

	}

	protected override void InitializeWeaponRangedPlayer()
	{
		throw new System.NotImplementedException();
	}
}
