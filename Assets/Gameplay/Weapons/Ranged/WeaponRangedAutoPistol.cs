using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WeaponRangedAutoPistol : WeaponRangedAbstract
{
	public override PlayerWeaponNames WeaponName => PlayerWeaponNames.AutoPistol;
	public override WeaponTypes WeaponType => WeaponTypes.Ranged;
	public override AmmoTypes PlayerWeaponAmmoType => AmmoTypes.Ammo9mm;
	protected override float _waitForAmmoRefillPlayer => 3.25f;
	public override float WeaponAttackSpeedRate => 0.133f;
	public override bool IsWeaponAuto => true;

	public override float WeaponRange => 30f;
	public override bool LeavesBulletHole => true;
	public override bool IsReloadingAnimationSingle => true;

	public override float TimeBetweenAbilityToAttack => throw new System.NotImplementedException();
	public override int NPCmagazineAmmoMax => 5;

	protected override float _waitForAmmoRefillNPC => 3.25f;

	private SkinnedMeshRenderer _bergmann1stPersonGunMesh;
	private SkinnedMeshRenderer _bergmann3rdPersonGunMesh;

	private Transform _ejectedBullet1stPersonSpawnPoint;
	private Transform _ejectedBullet3rdPersonSpawnPoint;
	[SerializeField] protected AudioClip _weaponSoundMagazineRemove;
	[SerializeField] protected AudioClip _weaponSoundMagazineInsert;
	private GameObject _ejectedBullet;

	private GameObject _magazine1stPersonOld;
	private GameObject _magazine3rdPersonOld;

	private GameObject _magazine1stPersonNew;
	private GameObject _magazine3rdPersonNew;

	protected override void InitializeWeaponRangedPlayer()
	{
		_bergmann1stPersonGunMesh = FirstPersonWeaponModelInstance.transform.Find("Weapon_Ranged_BergmannBayard_Gun").GetComponent<SkinnedMeshRenderer>();
		_bergmann3rdPersonGunMesh = ThirdPersonWeaponModelInstance.transform.Find("Weapon_Ranged_BergmannBayard_Gun").GetComponent<SkinnedMeshRenderer>();

		_ejectedBullet1stPersonSpawnPoint = FirstPersonWeaponModelInstance.transform.Find("SpawnBullet").GetComponent<Transform>();
		_ejectedBullet3rdPersonSpawnPoint = ThirdPersonWeaponModelInstance.transform.Find("SpawnBullet").GetComponent<Transform>();

		_ejectedBullet = ThirdPersonWeaponModelInstance.transform.Find("Bullet").gameObject;

		_magazine1stPersonOld = FirstPersonWeaponModelInstance.transform.Find("Magazine").gameObject;
		_magazine3rdPersonOld = ThirdPersonWeaponModelInstance.transform.Find("Magazine").gameObject;

		_playerCameraStateMachineController.OnFirstPersonCameraState += ShowMagazine1stPersonNewVisibility;
		_playerCameraStateMachineController.OnThirdPersonCameraState += HideMagazine1stPersonNewVisibility;
	}

	protected override void InitializeWeaponRangedNPC()
	{
		_bergmann3rdPersonGunMesh = gameObject.transform.Find("Weapon_Ranged_BergmannBayard_Gun").GetComponent<SkinnedMeshRenderer>();
		_ejectedBullet3rdPersonSpawnPoint = gameObject.transform.Find("SpawnBullet").GetComponent<Transform>();
		_ejectedBullet = gameObject.transform.Find("Bullet").gameObject;
		_magazine3rdPersonOld = gameObject.transform.Find("Magazine").gameObject;
	}

	private void ShowMagazine1stPersonNewVisibility()
	{
		if (_magazine1stPersonNew != null)
		{
			_magazine1stPersonNew.SetActive(true);
		}
		if (_magazine3rdPersonNew != null)
		{
			_magazine1stPersonNew.SetActive(false);
		}
	}

	private void HideMagazine1stPersonNewVisibility()
	{
		if (_magazine1stPersonNew != null)
		{
			_magazine1stPersonNew.SetActive(false);
		}
		if (_magazine3rdPersonNew != null)
		{
			_magazine1stPersonNew.SetActive(true);
		}
	}

	public override void OnHideWeaponPlayer()
	{
		_magazine1stPersonOld.SetActive(true);
		_magazine3rdPersonOld.SetActive(true);

		if (_magazine1stPersonNew != null)
		{
			Destroy(_magazine1stPersonNew);
		}

		if (_magazine3rdPersonNew != null)
		{
			Destroy(_magazine3rdPersonNew);
		}
	}


	protected override void ApplyWeaponRecoil()
	{
		_playerCameraController.ApplyWeaponRecoilAuto();
	}

	protected override IEnumerator OnSpecificShootMechanics()
	{
		float totalDuration = 0.08f;
		int shapeIndex = 0;
		float timer = 0f;
		while (timer < totalDuration)
		{
			if (timer < 0.02f)
			{
				float t = Mathf.Clamp01(timer / 0.02f);
				if (_isWeaponPlayer)
				{
					_bergmann1stPersonGunMesh.SetBlendShapeWeight(shapeIndex, Mathf.Lerp(0f, 100f, t));
				}
				_bergmann3rdPersonGunMesh.SetBlendShapeWeight(shapeIndex, Mathf.Lerp(0f, 100f, t));
			}
			else if (timer >= 0.02f && timer < 0.06f)
			{
				if (_isWeaponPlayer)
				{
					_bergmann1stPersonGunMesh.SetBlendShapeWeight(shapeIndex, 100f);
				}
				_bergmann3rdPersonGunMesh.SetBlendShapeWeight(shapeIndex, 100f);
				if (timer >= 0.04f && timer < 0.04f + Time.deltaTime)
				{
					EjectBullet();
				}
			}
			else if (timer >= 0.06f)
			{
				float t = Mathf.Clamp01((timer - 0.06f) / 0.02f);
				if (_isWeaponPlayer)
				{
					_bergmann1stPersonGunMesh.SetBlendShapeWeight(shapeIndex, Mathf.Lerp(100f, 0f, t));
				}
				_bergmann3rdPersonGunMesh.SetBlendShapeWeight(shapeIndex, Mathf.Lerp(100f, 0f, t));
			}
			timer += Time.deltaTime;
			yield return null;
		}

		if (_isWeaponPlayer)
		{
			_bergmann1stPersonGunMesh.SetBlendShapeWeight(shapeIndex, 0f);
		}
		_bergmann3rdPersonGunMesh.SetBlendShapeWeight(shapeIndex, 0f);
	}

	private void EjectBullet()
	{
		GameObject ejectedBullet = null;
		Transform spawnPoint = null;

		if (_isWeaponPlayer)
		{
			if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
			{
				spawnPoint = _ejectedBullet1stPersonSpawnPoint;
			}
			else
			{
				spawnPoint = _ejectedBullet3rdPersonSpawnPoint;
			}
		}

		if (_isWeaponPlayer == false)
		{
			spawnPoint = _ejectedBullet3rdPersonSpawnPoint;
		}

		ejectedBullet = Instantiate(_ejectedBullet, spawnPoint.position, spawnPoint.rotation);

		ejectedBullet.transform.SetParent(null);
		ejectedBullet.layer = LayerMask.NameToLayer("Default");

		if (_isWeaponPlayer)
		{
			SceneManager.MoveGameObjectToScene(ejectedBullet, SceneManager.GetSceneAt(1));
		}

		Renderer renderer = ejectedBullet.GetComponent<Renderer>();
		renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;

		Rigidbody rb = ejectedBullet.AddComponent<Rigidbody>();
		rb.useGravity = true;

		if (_isWeaponPlayer)
		{
			if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
			{
				rb.AddForce(_ejectedBullet1stPersonSpawnPoint.up * 3f, ForceMode.Impulse);
			}
			else
			{
				rb.AddForce(_ejectedBullet3rdPersonSpawnPoint.up * 3f, ForceMode.Impulse);
			}
		}

		if (_isWeaponPlayer == false)
		{
			rb.AddForce(_ejectedBullet3rdPersonSpawnPoint.up * 3f, ForceMode.Impulse);
		}

		StartCoroutine(AddColliderDelayed(ejectedBullet));
	}

	private IEnumerator AddColliderDelayed(GameObject obj)
	{
		yield return new WaitForSeconds(0.1f);
		obj.AddComponent<BoxCollider>();
	}

	public override IEnumerator ReloadWeaponNPC()
	{
		Coroutine animRoutine = StartCoroutine(_weaponAnimationOuter.ReloadNPC(this));

		StartCoroutine(ReloadMagazineVisibility());

		yield return new WaitForSeconds(_waitForAmmoRefillPlayer);

		NPCmagazineAmmoCurrent = NPCmagazineAmmoMax;

		_weaponAudioSource.PlayOneShot(_weaponSoundMagazineInsert);

		yield return animRoutine;

		//Debug.Log("Reloaded");
		yield return null;
	}

	public override IEnumerator ReloadWeaponPlayer(bool isSecondAnimation)
	{
		int ammoToAdd = Mathf.Min(PlayerAmmoReserve, PlayerMagazineAmmoMax - PlayerMagazineAmmoCurrent);
		var data = _playerResourcesAmmoManager.AmmoDictionary[PlayerWeaponAmmoType];

		Coroutine animRoutine = StartCoroutine(_playerWeaponAnimationController.PrepareForReloadingWeapon(this, IsReloadingAnimationSingle, isSecondAnimation));

		StartCoroutine(ReloadMagazineVisibility());

		yield return new WaitForSeconds(_waitForAmmoRefillPlayer);

		data.AmmoReserve -= ammoToAdd;
		_playerResourcesAmmoManager.AmmoDictionary[PlayerWeaponAmmoType] = data;
		PlayerMagazineAmmoCurrent += ammoToAdd;

		if (System.Enum.TryParse(WeaponName.ToString(), out PlayerWeaponNames parsedWeaponType))
		{
			_playerResourcesAmmoManager.NotifyReserveAmmoChanged(PlayerWeaponAmmoType, data.AmmoReserve);
			_playerResourcesAmmoManager.NotifyMagazineAmmoChanged(parsedWeaponType, PlayerWeaponAmmoType, PlayerMagazineAmmoCurrent);
		}

		_weaponAudioSource.PlayOneShot(_weaponSoundMagazineInsert);

		yield return animRoutine;

		//Debug.Log("Reloaded");
		yield return null;
	}

	private IEnumerator ReloadMagazineVisibility()
	{
		if (_isWeaponPlayer)
		{
			if (WeaponHandType == WeaponHandType.Right)
			{
				_magazine1stPersonNew = Instantiate(_magazine3rdPersonOld, _firstPersonLeftHandWeaponSlotTransform);
				_magazine3rdPersonNew = Instantiate(_magazine3rdPersonOld, _thirdPersonLeftHandWeaponSlotTransform);
			}
			else
			{
				_magazine1stPersonNew = Instantiate(_magazine3rdPersonOld, _firstPersonRightHandWeaponSlotTransform);
				_magazine3rdPersonNew = Instantiate(_magazine3rdPersonOld, _thirdPersonRightHandWeaponSlotTransform);

				_magazine1stPersonNew.transform.localScale = new Vector3(-1, 1, 1);
				_magazine3rdPersonNew.transform.localScale = new Vector3(-1, 1, 1);
			}
		}

		if (_isWeaponPlayer == false)
		{
			if (WeaponHandType == WeaponHandType.Right)
			{
				_magazine3rdPersonNew = Instantiate(_magazine3rdPersonOld, _thirdPersonLeftHandWeaponSlotTransform);
			}
			else
			{
				_magazine3rdPersonNew = Instantiate(_magazine3rdPersonOld, _thirdPersonRightHandWeaponSlotTransform);
				_magazine3rdPersonNew.transform.localScale = new Vector3(-1, 1, 1);
			}
		}


		if (_isWeaponPlayer)
		{
			_magazine1stPersonNew.transform.localPosition = Vector3.zero;
			_magazine1stPersonNew.transform.localRotation = Quaternion.identity;
		}
		_magazine3rdPersonNew.transform.localPosition = Vector3.zero;
		_magazine3rdPersonNew.transform.localRotation = Quaternion.identity;

		MeshRenderer meshRenderer1st = null;

		if (_isWeaponPlayer)
		{
			meshRenderer1st = _magazine1stPersonNew.GetComponent<MeshRenderer>();
		}
		MeshRenderer meshRenderer3rd = _magazine3rdPersonNew.GetComponent<MeshRenderer>();

		if (_isWeaponPlayer)
		{
			_magazine1stPersonNew.gameObject.layer = LayerMask.NameToLayer("FirstPerson");

			_magazine1stPersonNew.SetActive(false);
			meshRenderer1st.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
		}

		_magazine3rdPersonNew.SetActive(false);

		yield return new WaitForSeconds(1.09f);

		_weaponAudioSource.PlayOneShot(_weaponSoundMagazineRemove);

		if (_isWeaponPlayer)
		{
			_magazine1stPersonOld.SetActive(false);
		}
		_magazine3rdPersonOld.SetActive(false);

		if (_isWeaponPlayer)
		{
			if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
			{
				_magazine1stPersonNew.SetActive(true);
			}
			if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.ThirdPerson)
			{
				_magazine3rdPersonNew.SetActive(true);
			}
		}

		yield return new WaitForSeconds(0.7f);

		GameObject magazineTrownAway = Instantiate(_magazine3rdPersonNew, _magazine3rdPersonNew.transform.position, _magazine3rdPersonNew.transform.rotation);
		magazineTrownAway.transform.SetParent(null);
		magazineTrownAway.layer = LayerMask.NameToLayer("Default");

		if (_isWeaponPlayer)
		{
			SceneManager.MoveGameObjectToScene(magazineTrownAway, SceneManager.GetSceneAt(1));

			// is it needed?
		}

		Renderer renderer = magazineTrownAway.GetComponent<Renderer>();
		renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;

		Rigidbody rb = magazineTrownAway.AddComponent<Rigidbody>();
		rb.useGravity = true;

		magazineTrownAway.AddComponent<BoxCollider>();

		yield return new WaitForSeconds(1.46f);

		if (_isWeaponPlayer)
		{
			_magazine1stPersonOld.SetActive(true);
		}
		_magazine3rdPersonOld.SetActive(true);

		if (_isWeaponPlayer)
		{
			Destroy(_magazine1stPersonNew);
		}
		Destroy(_magazine3rdPersonNew);

		yield return null;
	}

	public override IEnumerator InspectWeaponAnimation()
	{
		throw new System.NotImplementedException();
	}


}