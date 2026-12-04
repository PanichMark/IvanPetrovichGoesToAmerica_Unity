using System.Collections;

public interface IWeaponAnimationOuter
{
	IEnumerator ShootNPC(WeaponAbstract weapon);
	IEnumerator ReloadNPC(WeaponRangedAbstract weapon);
}