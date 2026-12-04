using System.Collections;
using UnityEngine;

public class NPCweaponAnimationController : MonoBehaviour
{
	private NPCweaponController _NPCweaponController;
	private Animator _NPCweaponAnimator;
	private NPCdetectionVisualController _NPCdetectionVisualController;

	private int _layerAimUpDown;

	private int _layerWeaponRightEquip;
	private int _layerWeaponRightFullArm;
	private int _layerWeaponRightPalm;

	private int _layerWeaponLeftEquip;
	private int _layerWeaponLeftFullArm;
	private int _layerWeaponLeftPalm;
	
	private int _layerWeaponReload;

	private bool _isInitialized;

	private float _aimUpDownParameter;
	private bool _shouldAimUpDown;

	private Coroutine _currentEquipUnequipRoutine;

	public void Initialize(
		NPCdetectionVisualController NPCdetectionVisualController,
		NPCweaponController NPCweaponController,
		Animator NPCweaponAnimator)
	{
		_NPCdetectionVisualController = NPCdetectionVisualController;
		_NPCweaponController = NPCweaponController;
		_NPCweaponAnimator = NPCweaponAnimator;

		_layerAimUpDown = _NPCweaponAnimator.GetLayerIndex(AnimatorControllerHumanoidLayers.LayerLookUpDown.ToString());
		_layerWeaponRightEquip = _NPCweaponAnimator.GetLayerIndex(AnimatorControllerHumanoidLayers.LayerWeaponRightEquip.ToString());
		_layerWeaponRightPalm = _NPCweaponAnimator.GetLayerIndex(AnimatorControllerHumanoidLayers.LayerWeaponRightPalm.ToString());
		_layerWeaponRightFullArm = _NPCweaponAnimator.GetLayerIndex(AnimatorControllerHumanoidLayers.LayerWeaponRightFullArm.ToString());
		_layerWeaponLeftEquip = _NPCweaponAnimator.GetLayerIndex(AnimatorControllerHumanoidLayers.LayerWeaponLeftEquip.ToString());
		_layerWeaponLeftPalm = _NPCweaponAnimator.GetLayerIndex(AnimatorControllerHumanoidLayers.LayerWeaponLeftPalm.ToString());
		_layerWeaponLeftFullArm = _NPCweaponAnimator.GetLayerIndex(AnimatorControllerHumanoidLayers.LayerWeaponLeftFullArm.ToString());
		_layerWeaponReload = _NPCweaponAnimator.GetLayerIndex(AnimatorControllerHumanoidLayers.LayerWeaponBothArms.ToString());

		_aimUpDownParameter = _NPCweaponAnimator.GetFloat("UpDown");

		_isInitialized = true;

		_NPCweaponController.OnWeaponEquipBegin += EquipWeapon;
		_NPCweaponController.OnWeaponUnequipBegin += UnequipWeapon;
	}

	private void Update()
	{
		if (!_isInitialized)
		{
			return;
		}

		if (_shouldAimUpDown)
		{
			ProcessAimUpDown();
		}
	}

	private void OnDestroy()
	{
		_NPCweaponController.OnWeaponEquipBegin -= EquipWeapon;
		_NPCweaponController.OnWeaponUnequipBegin -= UnequipWeapon;
	}

	private void EquipWeapon(NPCweaponSlotTypes slotType, WeaponHandType handType, WeaponAbstract weaponType)
	{
		_shouldAimUpDown = true;

		if (slotType == NPCweaponSlotTypes.Belt)
		{
			_currentEquipUnequipRoutine = StartCoroutine(EquipBelt(handType, weaponType));
		}
		if (slotType == NPCweaponSlotTypes.Chest)
		{
			_currentEquipUnequipRoutine = StartCoroutine(EquipChest(weaponType));
		}
	}

	private IEnumerator EquipBelt(WeaponHandType handType, WeaponAbstract weapon)
	{
		if (handType == WeaponHandType.Right)
		{
			_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightEquip, 1);
			_NPCweaponAnimator.Play($"Weapon_Equip_Belt_{weapon.WeaponHandType}", _layerWeaponRightEquip);
		}

		if (handType == WeaponHandType.Left)
		{
			_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftEquip, 1);
			_NPCweaponAnimator.Play($"Weapon_Equip_Belt_{weapon.WeaponHandType}", _layerWeaponLeftEquip);
		}


		yield return null;
	}

	private IEnumerator EquipChest(WeaponAbstract weapon)
	{
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightEquip, 1);
		_NPCweaponAnimator.Play($"Weapon_Equip_Chest", _layerWeaponRightEquip);

		yield return null;
	}

	private void UnequipWeapon(NPCweaponSlotTypes slotType, WeaponHandType handType, WeaponAbstract weaponType)
	{
		
	}

	private IEnumerator UnequipBelt(WeaponHandType handType)
	{
		yield return null;
	}


	private IEnumerator UnequipChest()
	{
		yield return null;
	}

	private void ProcessAimUpDown()
	{
		float endValue;

		// Проверяем, видит ли NPC игрока
		if (_NPCdetectionVisualController.IsPlayerVisible)
		{
			// Игрок ВИДЕН: вычисляем целевой угол
			float angle = _NPCdetectionVisualController.RaycastAngleFromXAxis;
			float clampedAngle = Mathf.Clamp(angle, -70f, 70f);
			endValue = clampedAngle / 70f;
		}
		else
		{
			// Игрок НЕ ВИДЕН: целевое значение — 0 (нейтральное положение)
			endValue = 0f;
		}

		// Плавно интерполируем текущее значение к целевому (endValue)
		float rawLerp = Mathf.Lerp(_aimUpDownParameter, endValue, Time.deltaTime * 6f);
		_aimUpDownParameter = rawLerp;

		// Фиксируем значение, если мы почти достигли цели (чтобы не было микро-вибраций)
		if (Mathf.Abs(rawLerp - endValue) < 0.001f)
		{
			_aimUpDownParameter = endValue;
		}

		_NPCweaponAnimator.SetFloat("UpDown", _aimUpDownParameter);
	}

	private void EquipWeaponAnimation(NPCweaponSlotTypes slotType, WeaponAbstract weaponType)
	{

	}

	private void UnequipWeaponAnimation(NPCweaponSlotTypes slotType, WeaponAbstract weaponType)
	{

	}

	private void AttackWeaponAnimation(WeaponAbstract weaponType)
	{

	}

	private void ReloadRangedWeaponAnimation(WeaponRangedAbstract rangedWeaponType)
	{

	}
}