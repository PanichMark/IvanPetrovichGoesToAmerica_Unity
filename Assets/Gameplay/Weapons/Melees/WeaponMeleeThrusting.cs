using System.Collections;
using UnityEngine;

public class WeaponMeleeThrusting : WeaponMeleeAbstract
{
	public override float MeleeAttackDelay => throw new System.NotImplementedException();

	public override WeaponsMeleeTypes WeaponMeleeType => WeaponsMeleeTypes.Thrusting;

	public override PlayerWeaponNames WeaponName => PlayerWeaponNames.Rapier;

	public override WeaponTypes WeaponType => WeaponTypes.Melee;

	public override float TimeBetweenAbilityToAttack => throw new System.NotImplementedException();

	public override bool IsWeaponAuto => false;

	public override float WeaponAttackSpeedRate => throw new System.NotImplementedException();

	public override IEnumerator InspectWeaponAnimation()
	{
		yield return null;
		//throw new System.NotImplementedException();
	}

	protected override void InitializeWeaponMeleePlayer()
	{
		//throw new System.NotImplementedException();
	}
}
