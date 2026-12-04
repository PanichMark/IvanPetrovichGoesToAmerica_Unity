using System.Collections;

public interface IWeaponAnimationOuter
{
	IEnumerator NPCattackAnimation(WeaponAbstract weapon);
	IEnumerator ReloadNPC(WeaponRangedAbstract weapon);
}