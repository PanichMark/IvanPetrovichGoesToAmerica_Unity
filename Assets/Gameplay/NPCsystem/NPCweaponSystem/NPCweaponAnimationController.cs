using System.Collections;
using UnityEngine;

public class NPCweaponAnimationController : MonoBehaviour, IWeaponAnimationOuter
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
	
	private int _layerWeaponBothArms;

	private bool _isInitialized;

	private float _aimUpDownParameter;
	private bool _shouldAimUpDown;

	private Coroutine _currentEquipUnequipRoutine;
	private Coroutine _currentAttackRoutine;

	private NPCstateMachineController _NPCstateMachineController;

	public void Initialize(
		NPCstateMachineController NPCstateMachineController,
		NPCdetectionVisualController NPCdetectionVisualController,
		NPCweaponController NPCweaponController,
		Animator NPCweaponAnimator)
	{
		_NPCstateMachineController = NPCstateMachineController;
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
		_layerWeaponBothArms = _NPCweaponAnimator.GetLayerIndex(AnimatorControllerHumanoidLayers.LayerWeaponBothArms.ToString());

		_aimUpDownParameter = _NPCweaponAnimator.GetFloat("UpDown");

		_isInitialized = true;

		_NPCweaponController.OnWeaponEquipBegin += EquipWeapon;
		_NPCweaponController.OnWeaponUnequipBegin += UnequipWeapon;

		_NPCweaponController.OnWeaponDropped += OnWeaponDropped;
	}

	private void OnWeaponDropped()
	{

		DeactivateAllWeaponLayers();

		if (_currentEquipUnequipRoutine != null)
		{
			StopCoroutine(_currentEquipUnequipRoutine);
			_currentEquipUnequipRoutine = null;
		}

		if (_currentAttackRoutine != null)
		{
			StopCoroutine(_currentAttackRoutine);
			_currentAttackRoutine = null;
		}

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

		_NPCweaponController.OnWeaponDropped -= OnWeaponDropped;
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
		if (slotType == NPCweaponSlotTypes.Hand)
		{
			_currentEquipUnequipRoutine = StartCoroutine(EquipHand(handType, weaponType));
		}
	}

	private IEnumerator EquipHand(WeaponHandType handType, WeaponAbstract weapon)
	{
		if (handType == WeaponHandType.Right)
		{
			_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightEquip, 1);
			_NPCweaponAnimator.Play($"Weapon_{AnimationsHumanoidWeapons.Equip}_{NPCweaponSlotTypes.Hand}_{weapon.WeaponHandType}", _layerWeaponRightEquip);
			_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightPalm, 1);

			yield return new WaitForSeconds(0.583f);

			_NPCweaponController.EquipWeaponEnded();
		}

		if (handType == WeaponHandType.Left)
		{
			_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftEquip, 1);
			_NPCweaponAnimator.Play($"Weapon_{AnimationsHumanoidWeapons.Equip}_{NPCweaponSlotTypes.Hand}_{weapon.WeaponHandType}", _layerWeaponLeftEquip);
			_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftPalm, 1);

			yield return new WaitForSeconds(0.583f);

			_NPCweaponController.EquipWeaponEnded();
		}
	}

	private IEnumerator EquipBelt(WeaponHandType handType, WeaponAbstract weapon)
	{
		if (handType == WeaponHandType.Right)
		{
			_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightEquip, 1);
			_NPCweaponAnimator.Play($"Weapon_{AnimationsHumanoidWeapons.Equip}_{NPCweaponSlotTypes.Belt}_{weapon.WeaponHandType}", _layerWeaponRightEquip);

			yield return new WaitForSeconds(0.5f);

			_NPCweaponController.PlaceWeaponInHand();

			_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightPalm, 1);

			if (weapon is not WeaponMeleeAbstract meleeWeapon)
			{
				_NPCweaponAnimator.Play($"{weapon.WeaponType}_{weapon.WeaponName}_{AnimationsHumanoidWeapons.Hold}_{weapon.WeaponHandType}", _layerWeaponRightPalm);
			}
			else
			{
				_NPCweaponAnimator.Play($"{weapon.WeaponType}_{meleeWeapon.WeaponMeleeType}_{AnimationsHumanoidWeapons.Hold}_{weapon.WeaponHandType}", _layerWeaponRightPalm);
			}

			yield return new WaitForSeconds(0.625f);

			_NPCweaponController.EquipWeaponEnded();
		}

		if (handType == WeaponHandType.Left)
		{
			_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftEquip, 1);
			//Debug.Log($"Weapon_{AnimationsHumanoidWeapons.Equip}_{NPCweaponSlotTypes.Belt}_{weapon.WeaponHandType}");
			_NPCweaponAnimator.Play($"Weapon_{AnimationsHumanoidWeapons.Equip}_{NPCweaponSlotTypes.Belt}_{weapon.WeaponHandType}", _layerWeaponLeftEquip);

			yield return new WaitForSeconds(0.83f);

			_NPCweaponController.PlaceWeaponInHand();

			_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftPalm, 1);

			if (weapon is not WeaponMeleeAbstract meleeWeapon)
			{
				_NPCweaponAnimator.Play($"{weapon.WeaponType}_{weapon.WeaponName}_{AnimationsHumanoidWeapons.Hold}_{weapon.WeaponHandType}", _layerWeaponLeftPalm);
			}
			else
			{
				_NPCweaponAnimator.Play($"{weapon.WeaponType}_{meleeWeapon.WeaponMeleeType}_{AnimationsHumanoidWeapons.Hold}_{weapon.WeaponHandType}", _layerWeaponLeftPalm);
			}

			yield return new WaitForSeconds(1);

			_NPCweaponController.EquipWeaponEnded();
		}


		yield return null;
	}

	private IEnumerator EquipChest(WeaponAbstract weapon)
	{
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightEquip, 1);
		_NPCweaponAnimator.Play($"Weapon_{AnimationsHumanoidWeapons.Equip}_{NPCweaponSlotTypes.Chest}", _layerWeaponRightEquip);

		yield return new WaitForSeconds(0.83f);

		_NPCweaponController.PlaceWeaponInHand();

		_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightPalm, 1);
		_NPCweaponAnimator.Play($"{weapon.WeaponType}_{weapon.WeaponName}_{AnimationsHumanoidWeapons.Hold}_{weapon.WeaponHandType}", _layerWeaponRightPalm);

		yield return new WaitForSeconds(1.212f);

		_NPCweaponController.EquipWeaponEnded();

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

	public IEnumerator NPCattackAnimation(WeaponAbstract weapon)
	{
		if (weapon is WeaponMeleeAbstract meleeWeapon)
		{
			if (meleeWeapon.WeaponMeleeType == WeaponsMeleeTypes.Swinging)
			{
				_currentAttackRoutine = StartCoroutine(PlayFullArmAttackNPC(weapon, meleeWeapon.WeaponMeleeType.ToString()));
			}
			else if (meleeWeapon.WeaponMeleeType == WeaponsMeleeTypes.Thrusting)
			{
				_currentAttackRoutine = StartCoroutine(PlayFullArmAttackNPC(weapon, meleeWeapon.WeaponMeleeType.ToString()));
			}
			else
			{
				_currentAttackRoutine = StartCoroutine(PlayPalmAttackNPC(weapon, meleeWeapon.WeaponMeleeType.ToString()));
			}
		}
		else if (weapon is WeaponEugenicAbstract)
		{
			if (weapon.WeaponName == PlayerWeaponNames.GenieBreath)
			{
				_currentAttackRoutine = StartCoroutine(PlayFullArmAttackNPC(weapon, weapon.WeaponName.ToString()));
			}
			else
			{
				_currentAttackRoutine = StartCoroutine(PlayPalmAttackNPC(weapon, weapon.WeaponName.ToString()));
			}
		}
		else if (weapon is WeaponRangedAbstract)
		{
			_currentAttackRoutine = StartCoroutine(PlayPalmAttackNPC(weapon, weapon.WeaponName.ToString()));
		}
		else
		{
			_currentAttackRoutine = StartCoroutine(PlayPalmAttackNPC(weapon, weapon.WeaponName.ToString()));
		}

		yield return _currentAttackRoutine;
	}

	private IEnumerator PlayFullArmAttackNPC(WeaponAbstract weapon, string weaponAnimationName)
	{
		int equipLayer = GetWeaponEquipLayer(weapon.WeaponHandType);
		int palmLayer = GetWeaponPalmLayer(weapon.WeaponHandType);
		int fullArmLayer = GetWeaponFullArmLayer(weapon.WeaponHandType);

		_NPCweaponAnimator.SetLayerWeight(equipLayer, 0f);
		_NPCweaponAnimator.SetLayerWeight(palmLayer, 0f);
		_NPCweaponAnimator.SetLayerWeight(fullArmLayer, 1f);

		_NPCweaponAnimator.Play(
			$"{weapon.WeaponType}_{weaponAnimationName}_{AnimationsHumanoidWeapons.Attack}_{weapon.WeaponHandType}",
			fullArmLayer,
			0f);

		yield return new WaitForSeconds(weapon.WeaponAttackSpeedRate);

		_NPCweaponAnimator.SetLayerWeight(fullArmLayer, 0f);
		_NPCweaponAnimator.SetLayerWeight(palmLayer, 1f);
		_NPCweaponAnimator.SetLayerWeight(equipLayer, 1f);
		_NPCweaponAnimator.Play(
			$"{weapon.WeaponType}_{weaponAnimationName}_{AnimationsHumanoidWeapons.Hold}_{weapon.WeaponHandType}",
			palmLayer,
			0f);
	}

	private IEnumerator PlayPalmAttackNPC(WeaponAbstract weapon, string weaponAnimationName)
	{
		//int equipLayer = GetWeaponEquipLayer(weapon.WeaponHandType);
		int palmLayer = GetWeaponPalmLayer(weapon.WeaponHandType);
		int fullArmLayer = GetWeaponFullArmLayer(weapon.WeaponHandType);

		//_NPCweaponAnimator.SetLayerWeight(equipLayer, 0f);
		_NPCweaponAnimator.SetLayerWeight(palmLayer, 1f);
		_NPCweaponAnimator.SetLayerWeight(fullArmLayer, 0f);

		_NPCweaponAnimator.Play(
			$"{weapon.WeaponType}_{weaponAnimationName}_{AnimationsHumanoidWeapons.Attack}_{weapon.WeaponHandType}",
			palmLayer,
			0f);

		if (weapon.WeaponName is not PlayerWeaponNames.TeslaShock)
		{
			yield return new WaitForSeconds(weapon.WeaponAttackSpeedRate);
		}
		else
		{
			yield return new WaitForSeconds(2);
		}

		//_NPCweaponAnimator.SetLayerWeight(equipLayer, 1f);
		_NPCweaponAnimator.Play(
			$"{weapon.WeaponType}_{weaponAnimationName}_{AnimationsHumanoidWeapons.Hold}_{weapon.WeaponHandType}",
			palmLayer,
			0f);
	}

	public IEnumerator ReloadNPC(WeaponRangedAbstract weapon)
	{
		SetWeaponLayersForReload();

		string reloadAnimation = $"{weapon.WeaponType}_{weapon.WeaponName}_{AnimationsHumanoidWeapons.Reload}_{weapon.WeaponHandType}";
		
		_NPCweaponAnimator.Play(reloadAnimation, _layerWeaponBothArms, 0f);
		yield return null;
		yield return WaitForCurrentAnimation(_layerWeaponBothArms);

		RestoreWeaponLayersAfterReload(weapon);
	}

	private IEnumerator WaitForCurrentAnimation(int layer)
	{
		float animationLength = _NPCweaponAnimator.GetCurrentAnimatorStateInfo(layer).length;
		if (animationLength > 0f)
		{
			yield return new WaitForSeconds(animationLength);
		}
	}

	private int GetWeaponPalmLayer(WeaponHandType handType)
	{
		if (handType == WeaponHandType.Right)
		{
			return _layerWeaponRightPalm;
		}
		else
		{
			return _layerWeaponLeftPalm;
		}
	}

	private int GetWeaponFullArmLayer(WeaponHandType handType)
	{
		if (handType == WeaponHandType.Right)
		{
			return _layerWeaponRightFullArm;
		}
		else
		{
			return _layerWeaponLeftFullArm;
		}
	}

	private int GetWeaponEquipLayer(WeaponHandType handType)
	{
		if (handType == WeaponHandType.Right)
		{
			return _layerWeaponRightEquip;
		}
		else
		{
			return _layerWeaponLeftEquip;
		}
	}

	private string GetRevolverReloadInsertAnimation(WeaponHandType handType)
	{
		if (handType == WeaponHandType.Right)
		{
			return AnimationsHumanoidWeapons.Ranged_Revolver_ReloadInsert_Right.ToString();
		}
		else
		{
			return AnimationsHumanoidWeapons.Ranged_Revolver_ReloadInsert_Left.ToString();
		}
	}

	private void SetWeaponLayersForReload()
	{
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightEquip, 0f);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightFullArm, 0f);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightPalm, 0f);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftEquip, 0f);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftFullArm, 0f);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftPalm, 0f);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponBothArms, 1f);
	}

	private void RestoreWeaponLayersAfterReload(WeaponRangedAbstract weapon)
	{
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponBothArms, 0f);

		int equipLayer = GetWeaponEquipLayer(weapon.WeaponHandType);
		int palmLayer = GetWeaponPalmLayer(weapon.WeaponHandType);
		_NPCweaponAnimator.SetLayerWeight(equipLayer, 1f);
		_NPCweaponAnimator.SetLayerWeight(palmLayer, 1f);

		string weaponAnimationName = weapon.WeaponName.ToString();
		string holdAnimation = $"{weapon.WeaponType}_{weaponAnimationName}_{AnimationsHumanoidWeapons.Hold}_{weapon.WeaponHandType}";
		_NPCweaponAnimator.Play(holdAnimation, palmLayer, 0f);
	}

	private void DeactivateAllWeaponLayers()
	{
		_NPCweaponAnimator.SetLayerWeight(_layerAimUpDown, 0);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightEquip, 0);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightPalm, 0);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponRightFullArm, 0);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftEquip, 0);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftPalm, 0);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponLeftFullArm, 0);
		_NPCweaponAnimator.SetLayerWeight(_layerWeaponBothArms, 0);
	}
}