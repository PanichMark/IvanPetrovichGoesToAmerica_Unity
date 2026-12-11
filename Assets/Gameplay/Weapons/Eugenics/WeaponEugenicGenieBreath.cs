using System.Collections;
using UnityEngine;

public class WeaponEugenicGenieBreath : WeaponEugenicAbstract
{
	public override PlayerWeaponNames WeaponName => PlayerWeaponNames.GenieBreath;
	public override WeaponTypes WeaponType => WeaponTypes.Eugenic;
	public override int ManaCost => 40;
	public override bool IsWeaponAuto => false;
	private Vector3 _flightDirection;
	private Vector3 _targetPosition;
	public override float WeaponAttackSpeedRate => 1.4f;

	public override float TimeBetweenAbilityToAttack => throw new System.NotImplementedException();

	private GameObject _playerGameObject;
	private GameObject _playerCameraGameObject;
	private PlayerCameraStateMachineController _playerCameraStateMachineController;
	private float _eugenicAttackRangePlayer = 3f;
	private float _eugenicAttackRangeNPC = 2f;
	private float _eugenicScaleSpeedPlayer = 5f;
	private float _eugenicScaleSpeedNPC = 3f;
	private float _eugenicGenieBreathKnockbackForce = 10f;


	protected override void InitializeWeaponEugenicPlayer()
	{
	_playerCameraStateMachineController = ServiceLocator.Resolve<PlayerCameraStateMachineController>();
	_playerGameObject = ServiceLocator.Resolve(ServiceLocatorPlayerGameObjectsEnum.Player);
	_playerCameraGameObject = ServiceLocator.Resolve(ServiceLocatorPlayerGameObjectsEnum.PlayerCamera);
		//_playerWeaponController.OnAllWeaponsHidden += TurnEugenicVFXOff;

		if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
		{
			_VFXspawnPoint = _playerCameraGameObject.transform;
		}
		if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.ThirdPerson)
		{
			_VFXspawnPoint = _playerGameObject.transform;
		}

		_playerCameraStateMachineController.OnCameraStateChanged += ChangeVFXSpawnPoint;
	}

	protected override void InitializeWeaponEugenicNPC()
	{
		_VFXspawnPoint = _NPCuser.transform;
	}

	protected override IEnumerator SingleEugenicAttackPlayer()
	{
		_weaponAudioSource.PlayOneShot(_weaponSoundAttack);

		_currentWeaponPlayerEugenicAttackRoutine = StartCoroutine(_playerWeaponAnimationController.WeaponFullArmAttackAnimation(this, true));

		_playerResourcesManaManager.UseMana(ManaCost);

		if (_vfxInstanceAttack == null)
		{
			yield return new WaitForSeconds(0.52f);

			// Сохраняем данные для анимации ДО запуска корутины
			_flightDirection = _playerCameraGameObject.transform.forward.normalized;

			if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
			{
				_vfxInstanceAttack = Instantiate(
				_VFXeffect,
				_VFXspawnPoint.position,
				_VFXspawnPoint.rotation * Quaternion.Euler(0, 0, 0),
				_VFXspawnPoint.transform);
			}
			if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.ThirdPerson)
			{
				_vfxInstanceAttack = Instantiate(
					_VFXeffect,
					_VFXspawnPoint.position + Vector3.up * 1.2f,
					_playerCameraGameObject.transform.rotation * Quaternion.Euler(0, 0, 0),
					_VFXspawnPoint.transform);
			}

			_vfxInstanceAttack.transform.parent = null;

			Vector3 startPosition = _vfxInstanceAttack.transform.position;
			_targetPosition = startPosition + _flightDirection * _eugenicAttackRangePlayer;

			if (IsWeaponAuto == false)
			{
				IsWeaponAttacking = false;
			}

			StartCoroutine(AnimateAndDestroyVFX(_eugenicScaleSpeedPlayer, 0.4f));
		}

		Vector3 attackOrigin = _eugenicAttackDirection.transform.position + _eugenicAttackDirection.transform.forward * 1.5f;
		Collider[] hitColliders = Physics.OverlapSphere(attackOrigin, _eugenicAttackRangePlayer);

		foreach (Collider hit in hitColliders)
		{
			if (hit != _weaponUserCollider)
			{
				NPCstateMachineController NPCstateMachineController = hit.GetComponent<NPCstateMachineController>();
				if (NPCstateMachineController != null)
				{
					NPCstateMachineController.SetNPCState(NPCstateTypes.BlownAway);
				}

				IDamageable damageable = hit.GetComponent<IDamageable>();
				if (damageable != null)
				{
					damageable.TakeDamage(_weaponDamage);
				}

				IBreakable breakable = hit.GetComponent<IBreakable>();
				if (breakable != null)
				{
					breakable.TakeBreakDamage(_weaponDamage);
				}

				Rigidbody rb = hit.GetComponent<Rigidbody>();
				if (rb != null && !rb.isKinematic)
				{
					Vector3 knockbackDirection = _eugenicSourcePoint.transform.forward.normalized;
					rb.AddForce(knockbackDirection * _eugenicGenieBreathKnockbackForce, ForceMode.Impulse);
				}
			}
		}

		yield return _currentWeaponPlayerEugenicAttackRoutine;

		IsWeaponAttacking = false;
	}

	protected override IEnumerator SingleEugenicAttackNPC()
	{
		_weaponAudioSource.PlayOneShot(_weaponSoundAttack);

		_currentWeaponPlayerEugenicAttackRoutine = StartCoroutine(_weaponAnimationOuter.NPCattackAnimation(this));

		if (_vfxInstanceAttack == null)
		{
			yield return new WaitForSeconds(0.52f);

			// Сохраняем данные для анимации ДО запуска корутины
			_flightDirection = -_eugenicSourcePoint.transform.right.normalized;

		
			_vfxInstanceAttack = Instantiate(
			_VFXeffect,
			_VFXspawnPoint.position + new Vector3(0, 1.2f, 0),
			_VFXspawnPoint.rotation * Quaternion.Euler(0, 0, 0),
			_VFXspawnPoint.transform);
			


			_vfxInstanceAttack.transform.parent = null;

			Vector3 startPosition = _vfxInstanceAttack.transform.position;
			_targetPosition = startPosition + _flightDirection * _eugenicAttackRangeNPC;

			IsWeaponAttacking = false;

			StartCoroutine(AnimateAndDestroyVFX(_eugenicScaleSpeedNPC, 0.55f));
		}

		Vector3 attackOrigin = _eugenicAttackDirection.transform.position + _eugenicAttackDirection.transform.forward * 1.5f;
		Collider[] hitColliders = Physics.OverlapSphere(attackOrigin, _eugenicAttackRangePlayer);
		foreach (Collider hit in hitColliders)
		{
			if (hit != _weaponUserCollider)
			{
				NPCstateMachineController NPCstateMachineController = hit.GetComponent<NPCstateMachineController>();
				if (NPCstateMachineController != null)
				{
					NPCstateMachineController.SetNPCState(NPCstateTypes.BlownAway);
				}

				IDamageable damageable = hit.GetComponent<IDamageable>();
				if (damageable != null)
				{
					damageable.TakeDamage(_weaponDamage);
				}

				IBreakable breakable = hit.GetComponent<IBreakable>();
				if (breakable != null)
				{
					breakable.TakeBreakDamage(_weaponDamage);
				}

				Rigidbody rb = hit.GetComponent<Rigidbody>();
				if (rb != null && !rb.isKinematic)
				{
					Vector3 knockbackDirection = _eugenicSourcePoint.transform.forward.normalized;
					rb.AddForce(knockbackDirection * _eugenicGenieBreathKnockbackForce, ForceMode.Impulse);
				}
			}
		}

		yield return _currentWeaponPlayerEugenicAttackRoutine;

		IsWeaponAttacking = false;
	}

	private IEnumerator AnimateAndDestroyVFX(float scaleSpeed, float duration)
	{
		float elapsedTime = 0f;

		Vector3 startScale = _vfxInstanceAttack.transform.localScale;
		// Возвращаем логику из вашего исходного кода для масштаба
		Vector3 targetScale = startScale * _eugenicAttackRangePlayer * scaleSpeed;

		// Сохраняем стартовую позицию один раз здесь
		Vector3 startPosition = _vfxInstanceAttack.transform.position;

		while (elapsedTime < duration)
		{
			elapsedTime += Time.deltaTime;

			// Линейный прогресс от 0 до 1
			float linearT = Mathf.Clamp01(elapsedTime / duration);

			// Применяем функцию SmoothStep для нелинейности (ease-in-out)
			// Это уберет "эффект резины" и сделает полет кинематографичным
			float smoothT = Mathf.SmoothStep(0f, 1f, linearT);

			// Позиция теперь вычисляется строго между двумя зафиксированными точками,
			// а коэффициент времени делает движение плавным.
			_vfxInstanceAttack.transform.position = Vector3.Lerp(
				startPosition,
				_targetPosition,
				smoothT
			);

			_vfxInstanceAttack.transform.localScale = Vector3.Lerp(startScale, targetScale, smoothT);

			yield return null;
		}

		// Фиксация финальных значений на случай микро-ошибок точности
		_vfxInstanceAttack.transform.position = _targetPosition;
		_vfxInstanceAttack.transform.localScale = targetScale;

		Destroy(_vfxInstanceAttack);
		_vfxInstanceAttack = null;
	}

	private void ChangeVFXSpawnPoint()
	{
		if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
		{
			_VFXspawnPoint = _playerCameraGameObject.transform;
		}
		if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.ThirdPerson)
		{
			_VFXspawnPoint = _playerGameObject.transform;
		}
	}

	private void OnDestroy()
	{
		//Debug.Log("2222222222222222");
		if (_playerCameraStateMachineController != null)
		{
			_playerCameraStateMachineController.OnCameraStateChanged -= ChangeVFXSpawnPoint;
		}

		if (_playerWeaponController != null)
		{
			//_playerWeaponController.OnAllWeaponsHidden -= TurnEugenicVFXOff;
		}
	}

	public override void TurnEugenicVFXOff()
	{
		if (_vfxInstanceAttack != null)
		{
			Destroy(_vfxInstanceAttack);
			_vfxInstanceAttack = null;
		}
	}

	protected override void ChangeEugenicInspectVFXtransform()
	{
		_vfxInstanceInspectRight.transform.localScale *= 1.5f;
		_vfxInstanceInspectLeft.transform.localScale *= 1.5f;

		_vfxInstanceInspectRight.transform.localPosition += new Vector3(0f, 0, -0.185f);
		_vfxInstanceInspectLeft.transform.localPosition += new Vector3(0f, 0, -0.185f);
	}
}