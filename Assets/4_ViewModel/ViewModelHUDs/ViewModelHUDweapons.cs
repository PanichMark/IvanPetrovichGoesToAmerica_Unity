using UnityEngine;

public class ViewModelHUDweapons : ViewModelAbstract
{
	public GameObject HUDammo;
	public GameObject TextRightWeaponAmmoMagazineNumber;
	public GameObject TextRightWeaponAmmoReserveNumber;
	public GameObject RightWeaponAmmoBox;
	public GameObject TextLeftWeaponAmmoMagazineNumber;
	public GameObject TextLeftWeaponAmmoReserveNumber;
	public GameObject LeftWeaponAmmoBox;

	public GameObject HUDcrosshiars;

	public GameObject CrosshairRevolver;

	public GameObject CrosshairAutoPistol;
	public GameObject[] ListCrosshairPartsAutoPistol = new GameObject[4];

	public GameObject CrosshairShotgun;
	public GameObject[] ListCrosshairPartsShotgun = new GameObject[4];

	public GameObject CrosshairTranquilizer;

	public GameObject CrosshairCrossbow;
	public GameObject[] ListCrosshairTypesCrossbow = new GameObject[4];

	public ViewModelHUDweapons(GameObject canvas)
	{
		HUDammo = FindDeepGameObject(canvas, "HUDammo");
		TextRightWeaponAmmoMagazineNumber = FindDeepGameObject(canvas, "TextRightWeaponAmmoMagazineNumber");
		TextRightWeaponAmmoReserveNumber = FindDeepGameObject(canvas, "TextRightWeaponAmmoReserveNumber");
		RightWeaponAmmoBox = FindDeepGameObject(canvas, "RightWeaponAmmoBox");
		TextLeftWeaponAmmoMagazineNumber = FindDeepGameObject(canvas, "TextLeftWeaponAmmoMagazineNumber");
		TextLeftWeaponAmmoReserveNumber = FindDeepGameObject(canvas, "TextLeftWeaponAmmoReserveNumber");
		LeftWeaponAmmoBox = FindDeepGameObject(canvas, "LeftWeaponAmmoBox");

		HUDcrosshiars = FindDeepGameObject(canvas, "HUDcrosshairs");

		CrosshairRevolver = FindDeepGameObject(HUDcrosshiars, "CrosshairRevolver");

		CrosshairAutoPistol = FindDeepGameObject(HUDcrosshiars, "CrosshairAutoPistol");
		for (int i = 0; i < ListCrosshairPartsAutoPistol.Length; i++)
		{
			ListCrosshairPartsAutoPistol[i] = FindDeepGameObject(CrosshairAutoPistol, $"CrosshairAutoPistolPart{i + 1}");
		}

		CrosshairShotgun = FindDeepGameObject(HUDcrosshiars, "CrosshairShotgun");
		for (int i = 0; i < ListCrosshairPartsShotgun.Length; i++)
		{
			ListCrosshairPartsShotgun[i] = FindDeepGameObject(CrosshairShotgun, $"CrosshairShotgunPart{i + 1}");
		}

		CrosshairTranquilizer = FindDeepGameObject(HUDcrosshiars, "CrosshairTranquilizer");

		CrosshairCrossbow = FindDeepGameObject(HUDcrosshiars, "CrosshairCrossbow");
		ListCrosshairTypesCrossbow[0] = FindDeepGameObject(CrosshairCrossbow, "CrosshairCrossbowDefault");
		ListCrosshairTypesCrossbow[1] = FindDeepGameObject(CrosshairCrossbow, "CrosshairCrossbowPlungingAvailable");
		ListCrosshairTypesCrossbow[2] = FindDeepGameObject(CrosshairCrossbow, "CrosshairCrossbowHookingObjectAvailable");
		ListCrosshairTypesCrossbow[3] = FindDeepGameObject(CrosshairCrossbow, "CrosshairCrossbowFail");
	}
}