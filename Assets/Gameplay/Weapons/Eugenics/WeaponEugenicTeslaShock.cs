using UnityEngine;
using System.Collections;

public class WeaponEugenicTeslaShock : WeaponEugenicAbstract
{
	public override PlayerWeaponNames WeaponName => PlayerWeaponNames.TeslaShock;
	public override WeaponTypes WeaponType => WeaponTypes.Eugenic;
	public override int ManaCost => 5;
	private PlayerCameraStateMachineController _playerCameraStateMachineController;
	public override float WeaponAttackSpeedRate => 0.4f;
	public override bool IsWeaponAuto => true;
	public float AttackRange => 2f;

	public override float TimeBetweenAbilityToAttack => 0.41f;

	protected override void InitializeWeaponEugenicPlayer()
	{
		_playerCameraStateMachineController = ServiceLocator.Resolve<PlayerCameraStateMachineController>();


		if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
		{
			_VFXspawnPoint = FirstPersonWeaponModelInstance.transform;
		}
		if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.ThirdPerson)
		{
			_VFXspawnPoint = ThirdPersonWeaponModelInstance.transform;
		}

		_playerCameraStateMachineController.OnCameraStateChanged += ChangeVFXSpawnPoint;
	}

	protected override void InitializeWeaponEugenicNPC()
	{
		if (WeaponHandType == WeaponHandType.Right)
		{
			_VFXspawnPoint = _NPCuser.transform.Find("NPC_3Dmodel/ArmatureHitbox/Armature_Humanoid/Root/Spine/Arm.R/Forearm.R/Palm.R");
		}
		else
		{
			_VFXspawnPoint = _NPCuser.transform.Find("NPC_3Dmodel/ArmatureHitbox/Armature_Humanoid/Root/Spine/Arm.L/Forearm.L/Palm.L");
		}
	}


	public override IEnumerator AutoAttackWeaponPlayerCourutine()
	{
		while (true)
		{
			//Debug.Log("scvwergerg");

			if (!IsWeaponPlayerAutoAttacking)
			{
				
				IsWeaponAttacking = false;
				

				//Debug.Log("STOP!!!");
				break;
			}

		

			if (_playerResourcesManaManager.CurrentPlayerMana < ManaCost)
			{
				IsWeaponPlayerAutoAttacking = false;


				IsWeaponAttacking = false;
				

				//Debug.Log("STOP AMAN!!!!!!");
				break;
			}

			StartCoroutine(SingleEugenicAttackPlayer());

			yield return new WaitForSeconds(0.8f);
		}
		_currentWeaponPlayerAutoAttackCourutine = null;

	
	}

	protected override IEnumerator SingleEugenicAttackPlayer()
	{
	


		//Debug.Log("SINGLE BRUH!");

		_currentWeaponPlayerEugenicAttackRoutine = StartCoroutine(_playerWeaponAnimationController.WeaponPalmAttackAnimation(this));

		if (!_weaponAudioSource.isPlaying)
		{
			_weaponAudioSource.PlayOneShot(_weaponSoundAttack);
		}

		if (_vfxInstanceAttack == null)
		{
			StartCoroutine(ShowVFX());
		}

		_playerResourcesManaManager.UseMana(ManaCost);

		Vector3 attackOrigin = _eugenicAttackDirection.transform.position + _eugenicAttackDirection.transform.forward * 1.5f;

		Collider[] hitColliders = Physics.OverlapSphere(attackOrigin, AttackRange);

		foreach (Collider hit in hitColliders)
		{
			if (hit != _weaponUserCollider)
			{
				NPCstateMachineController NPCstateMachineController = hit.GetComponent<NPCstateMachineController>();
				if (NPCstateMachineController != null)
				{
					if (NPCstateMachineController.CurrentNPCState != NPCstateTypes.Strangled &&
						NPCstateMachineController.CurrentNPCState != NPCstateTypes.Hooked &&
						NPCstateMachineController.CurrentNPCState != NPCstateTypes.BlownAway &&
						NPCstateMachineController.CurrentNPCState != NPCstateTypes.Carried &&
						NPCstateMachineController.CurrentNPCState != NPCstateTypes.Dizzy &&
						NPCstateMachineController.CurrentNPCState != NPCstateTypes.Unconscious &&
						NPCstateMachineController.CurrentNPCState != NPCstateTypes.Dying &&
						NPCstateMachineController.CurrentNPCState != NPCstateTypes.Dead)

					NPCstateMachineController.SetNPCState(NPCstateTypes.ElectroShocked);
				}

				IDamageable damageable = hit.GetComponent<IDamageable>();
				if (damageable != null)
				{
					damageable.TakeDamage(_weaponDamage);
					Debug.Log($"[{WeaponName}] Нанесено {_weaponDamage} урона объекту: {hit.name}");
				}

				IElectroShockable electroShokable = hit.GetComponent<IElectroShockable>();
				if (electroShokable != null)
				{
					electroShokable.Electrify(_weaponDamage);
					Debug.Log($"[{WeaponName}] Электроударил {hit.name}");
				}
			}

		
		}

		yield return _currentWeaponPlayerEugenicAttackRoutine;


		_currentWeaponPlayerEugenicAttackRoutine = null;
	}

	protected override IEnumerator SingleEugenicAttackNPC()
	{

		if (WeaponHandType == WeaponHandType.Right)
		{
			_eugenicVFxmeshRenderer3rdPersonRight.material = _materialStatic;
		}
		else
		{
			_eugenicVFxmeshRenderer3rdPersonLeft.material = _materialStatic;
		}

		//Debug.Log("SINGLE BRUH!");

		_currentWeaponPlayerEugenicAttackRoutine = StartCoroutine(_weaponAnimationOuter.NPCattackAnimation(this));

		if (!_weaponAudioSource.isPlaying)
		{
			_weaponAudioSource.PlayOneShot(_weaponSoundAttack);
		}

		if (_vfxInstanceAttack == null)
		{
			StartCoroutine(ShowVFX());
		}


		Vector3 attackOrigin = _eugenicAttackDirection.transform.position + _eugenicAttackDirection.transform.forward * 1.5f;

		Collider[] hitColliders = Physics.OverlapSphere(attackOrigin, AttackRange);

		int howManyTimesNPCattacks = 0;

		while (true)
		{
			foreach (Collider hit in hitColliders)
			{
				if (hit != _weaponUserCollider)
				{
					NPCstateMachineController NPCstateMachineController = hit.GetComponent<NPCstateMachineController>();
					if (NPCstateMachineController != null)
					{
						if (NPCstateMachineController.CurrentNPCState != NPCstateTypes.Strangled &&
							NPCstateMachineController.CurrentNPCState != NPCstateTypes.Hooked &&
							NPCstateMachineController.CurrentNPCState != NPCstateTypes.BlownAway &&
							NPCstateMachineController.CurrentNPCState != NPCstateTypes.Carried &&
							NPCstateMachineController.CurrentNPCState != NPCstateTypes.Dizzy &&
							NPCstateMachineController.CurrentNPCState != NPCstateTypes.Unconscious &&
							NPCstateMachineController.CurrentNPCState != NPCstateTypes.Dying &&
							NPCstateMachineController.CurrentNPCState != NPCstateTypes.Dead)

							NPCstateMachineController.SetNPCState(NPCstateTypes.ElectroShocked);
					}

					IDamageable damageable = hit.GetComponent<IDamageable>();
					if (damageable != null)
					{
						damageable.TakeDamage(_weaponDamage);
						Debug.Log($"[{WeaponName}] Нанесено {_weaponDamage} урона объекту: {hit.name}");
					}

					IElectroShockable electroShokable = hit.GetComponent<IElectroShockable>();
					if (electroShokable != null)
					{
						electroShokable.Electrify(_weaponDamage);
						Debug.Log($"[{WeaponName}] Электроударил {hit.name}");
					}
				}
			}

			yield return new WaitForSeconds (0.4f);
			howManyTimesNPCattacks++;

			if (howManyTimesNPCattacks == 5)
			{
				break;
			}
		}

	

		yield return _currentWeaponPlayerEugenicAttackRoutine;


		_currentWeaponPlayerEugenicAttackRoutine = null;

		if (WeaponHandType == WeaponHandType.Right)
		{
			_eugenicVFxmeshRenderer3rdPersonRight.material = _materialAnimated;
		}
		else
		{
			_eugenicVFxmeshRenderer3rdPersonLeft.material = _materialAnimated;
		}

		IsWeaponAttacking = false;
	}

	private void OnDestroy()
	{
		if (_playerCameraStateMachineController != null)
		{
			_playerCameraStateMachineController.OnCameraStateChanged -= ChangeVFXSpawnPoint;
		}

		if (_playerWeaponController != null)
		{
			//_playerWeaponController.OnAllWeaponsHidden -= TurnEugenicVFXOff;
		}
	}
	
	private IEnumerator ShowVFX()
	{
		if (WeaponHandType == WeaponHandType.Right)
		{
			if (_isWeaponPlayer)
			{
				_vfxInstanceAttack = Instantiate(
				_VFXeffect,
				_VFXspawnPoint.position,
				_VFXspawnPoint.rotation * Quaternion.Euler(24, -45, 0),
				_VFXspawnPoint.transform);
			}
			else
			{
				_vfxInstanceAttack = Instantiate(
				_VFXeffect,
				_VFXspawnPoint.position,
				_VFXspawnPoint.rotation * Quaternion.Euler(-132, 0, 77),
				_VFXspawnPoint.transform);
			}
		}
		else
		{
			if (_isWeaponPlayer)
			{
				_vfxInstanceAttack = Instantiate(
				_VFXeffect,
				_VFXspawnPoint.position,
				_VFXspawnPoint.rotation * Quaternion.Euler(12, 45, 0),
				_VFXspawnPoint.transform);
			}
			else
			{
				_vfxInstanceAttack = Instantiate(
				_VFXeffect,
				_VFXspawnPoint.position + new Vector3(0.012f, 0.013f, -0.082f),
				_VFXspawnPoint.rotation * Quaternion.Euler(-132, 0, 77),
				_VFXspawnPoint.transform);
			}
		}

		if (_isWeaponPlayer)
		{
			if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
			{
				_vfxInstanceAttack.layer = LayerMask.NameToLayer("FirstPerson");
			}
		}

		_vfxInstanceAttack.transform.localScale = Vector3.one;

		while (true)
		{
			float endTime = 0;

			if (_isWeaponPlayer)
			{
				endTime = Time.time + WeaponAttackSpeedRate;
			}
			else
			{
				endTime = Time.time + 2;
			}

			yield return new WaitUntil(() => Time.time >= endTime);

			if (_isWeaponPlayer)
			{
				if (!IsWeaponPlayerAutoAttacking)
				{
					TurnEugenicVFXOff();
					yield break;
				}
			}
			else
			{
				TurnEugenicVFXOff();
				yield break;
			}
		}
	}

	private void ChangeVFXSpawnPoint()
	{
		if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
		{
			_VFXspawnPoint = FirstPersonWeaponModelInstance.transform;
		}
		if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.ThirdPerson)
		{
			_VFXspawnPoint = ThirdPersonWeaponModelInstance.transform;
		}

		if (_vfxInstanceAttack != null)
		{
			TurnEugenicVFXOff();
			StartCoroutine(ShowVFX());
		}
	}

	public override void TurnEugenicVFXOff()
	{
		//Debug.Log("TURN OFF!");
		Destroy(_vfxInstanceAttack);
	}

	protected override void ChangeEugenicInspectVFXtransform()
	{
		_vfxInstanceInspectRight.transform.localScale *= 0.3f;
		_vfxInstanceInspectLeft.transform.localScale *= 0.3f;

		_vfxInstanceInspectRight.transform.localRotation *= Quaternion.Euler(0f, -90f, 0f);
		_vfxInstanceInspectLeft.transform.localRotation *= Quaternion.Euler(0f, 90f, 0f);
	}


}