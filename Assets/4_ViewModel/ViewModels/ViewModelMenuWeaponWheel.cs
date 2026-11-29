using UnityEngine;

public class ViewModelMenuWeaponWheel : ViewModelAbstract
{
	public GameObject GameObjectWeaponWheelSegment;

	public GameObject TextWeaponWheelWeaponName;
	public GameObject ImageWeaponWheelWeaponIcon;
	public GameObject TextWeaponAmmoMagazineNumber;
	public GameObject TextWeaponAmmoReserveNumber;
	public GameObject TextWeaponAmmoSeparator;

	public GameObject WeaponWheelRadius;

	public GameObject TextWeaponWheelHandType;

	public GameObject ButtonUseHealingItem;
	public GameObject TextHealingItemNumber;

	public GameObject ButtonUseManaReplenishItem;
	public GameObject TextManaReplenishItemNumber;

	public GameObject TextWeaponWheelUnavailable;

	public GameObject WeaponWheelData;

	public ViewModelMenuWeaponWheel(GameObject canvas)
	{
		GameObjectWeaponWheelSegment = Resources.Load<GameObject>("WeaponSystem/WeaponWheelSegment");
		
		TextWeaponWheelWeaponName = FindDeepGameObject(canvas, "TextWeaponWheelWeapon");
		ImageWeaponWheelWeaponIcon = FindDeepGameObject(canvas, "ImageWeaponWheelWeapon");
		TextWeaponAmmoMagazineNumber = FindDeepGameObject(canvas, "WeaponAmmoMagazineNumber");
		TextWeaponAmmoReserveNumber = FindDeepGameObject(canvas, "WeaponAmmoReserveNumber");
		TextWeaponAmmoSeparator = FindDeepGameObject(canvas, "WeaponAmmoSeparator");

		WeaponWheelRadius = FindDeepGameObject(canvas, "Radius");
		
		TextWeaponWheelHandType = FindDeepGameObject(canvas, "TextWeaponWheelHandType");

		ButtonUseHealingItem = FindDeepGameObject(canvas, "ButtonUseHealingItem");
		TextHealingItemNumber = FindDeepGameObject(canvas, "TextHealingItemNumber");

		ButtonUseManaReplenishItem = FindDeepGameObject(canvas, "ButtonUseManaReplenishItem");
		TextManaReplenishItemNumber = FindDeepGameObject(canvas, "TextManaReplenishItemNumber");

		TextWeaponWheelUnavailable = FindDeepGameObject(canvas, "TextWeaponWheelUnavailable");

		WeaponWheelData = FindDeepGameObject(canvas, "WeaponWheelData");
	}
}