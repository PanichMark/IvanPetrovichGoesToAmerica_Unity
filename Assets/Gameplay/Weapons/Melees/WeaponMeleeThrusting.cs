using System.Collections;
using UnityEngine;

public class WeaponMeleeThrusting : WeaponMeleeAbstract
{
	public override float MeleeAttackDelay => 0.2f;

	public override WeaponsMeleeTypes WeaponMeleeType => WeaponsMeleeTypes.Thrusting;

	public override PlayerWeaponNames WeaponName => PlayerWeaponNames.Rapier;

	public override WeaponTypes WeaponType => WeaponTypes.Melee;

	public override float TimeBetweenAbilityToAttack => throw new System.NotImplementedException();

	public override bool IsWeaponAuto => false;

	public override float WeaponAttackSpeedRate => 0.4f;



	protected override void InitializeWeaponMeleePlayer()
	{
		//throw new System.NotImplementedException();
	}
}
