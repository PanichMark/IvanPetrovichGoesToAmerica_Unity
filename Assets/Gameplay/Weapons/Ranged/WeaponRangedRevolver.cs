using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WeaponRangedRevolver : WeaponRangedAbstract
{
	public override PlayerWeaponNames WeaponName => PlayerWeaponNames.Revolver;
	public override WeaponTypes WeaponType => WeaponTypes.Ranged;
	public override AmmoTypes PlayerWeaponAmmoType => AmmoTypes.Ammo9mm;
	public override bool IsWeaponAuto => false;
	public override float WeaponAttackSpeedRate => 0.167f;
	public override bool LeavesBulletHole => true;
	protected override float _waitForAmmoRefillNPC => 1.2f;

	[SerializeField] protected AudioClip _weaponSoundCartridgeEject;
	[SerializeField] protected AudioClip _weaponSoundCartridgeInsert;
	public override int NPCmagazineAmmoMax => 5;
	protected override float _waitForAmmoRefillPlayer => _waitForAmmoRefillRevolver;

	public override bool IsReloadingAnimationSingle => false;

	private float _waitForAmmoRefillRevolver;

	private GameObject _cartridge1stPerson;
	private GameObject _cartridge3rdPerson;
	private GameObject _ejectedCartridge;

	private GameObject[] _bullets1stPerson = new GameObject[5];
	private GameObject[] _bullets3rdPerson = new GameObject[5];

	private Vector3 _cartridgeOriginalPosition;

	private SkinnedMeshRenderer _revolver1stPersonGunMesh;
	private SkinnedMeshRenderer _revolver3rdPersonGunMesh;

	public int CartgridgeSlidingStep {  get; set; }

	public override float WeaponRange => 50f;

	public override float TimeBetweenAbilityToAttack => throw new System.NotImplementedException();

	protected override void InitializeWeaponRangedPlayer()
	{
		_revolver1stPersonGunMesh = FirstPersonWeaponModelInstance.transform.Find("Gun").GetComponent<SkinnedMeshRenderer>();
		_revolver3rdPersonGunMesh = ThirdPersonWeaponModelInstance.transform.Find("Gun").GetComponent<SkinnedMeshRenderer>();

		_cartridge1stPerson = FirstPersonWeaponModelInstance.transform.Find("Cartridge").gameObject;
		_cartridge3rdPerson = ThirdPersonWeaponModelInstance.transform.Find("Cartridge").gameObject;

		_cartridgeOriginalPosition = _cartridge1stPerson.transform.localPosition;

		for (int i = 0; i < PlayerMagazineAmmoMax; i++)
		{
			_bullets1stPerson[i] = _cartridge1stPerson.transform.Find($"Bullet{i + 1}").gameObject;
			_bullets3rdPerson[i] = _cartridge3rdPerson.transform.Find($"Bullet{i + 1}").gameObject;

		}

		ReapplyCartridgePositionPlayer();
	}

	protected override void InitializeWeaponRangedNPC()
	{
		_revolver3rdPersonGunMesh = gameObject.transform.Find("Gun").GetComponent<SkinnedMeshRenderer>();
		_cartridge3rdPerson = gameObject.transform.Find("Cartridge").gameObject;
		_cartridgeOriginalPosition = _cartridge3rdPerson.transform.localPosition;

		for (int i = 0; i < NPCmagazineAmmoMax; i++)
		{
			_bullets3rdPerson[i] = _cartridge3rdPerson.transform.Find($"Bullet{i + 1}").gameObject;
		}

	}

	public override void OnHideWeaponPlayer()
	{
		if (PlayerMagazineAmmoCurrent > 0)
		{
			_cartridge1stPerson.SetActive(true);
			_cartridge3rdPerson.SetActive(true);
		}
	}

	protected override void ApplyWeaponRecoil()
	{
		_playerCameraController.ApplyWeaponRecoilSingle(2, 0.02f, 0.08f);
	}

	private void ReapplyCartridgePositionPlayer()
	{
		if (PlayerMagazineAmmoCurrent == 0)
		{

			_cartridge1stPerson.SetActive(false);
			
			_cartridge3rdPerson.SetActive(false);
			return;
		}

		CartgridgeSlidingStep = PlayerMagazineAmmoMax - PlayerMagazineAmmoCurrent;

		if (CartgridgeSlidingStep > 0)
		{
			
			_cartridge1stPerson.transform.localPosition += new Vector3(0.025f * (CartgridgeSlidingStep), 0, 0);
			
			_cartridge3rdPerson.transform.localPosition += new Vector3(0.025f * (CartgridgeSlidingStep), 0, 0);

			for (int i = 0; i <= CartgridgeSlidingStep; i++)
			{
				_bullets3rdPerson[i].SetActive(false);
				_bullets1stPerson[i].SetActive(false);
			}
		}
	}

	private void HideUsedHarmonicaBullet()
	{
		if (_isWeaponPlayer)
		{
			_bullets1stPerson[CartgridgeSlidingStep].SetActive(false);
		}
		_bullets3rdPerson[CartgridgeSlidingStep].SetActive(false);

		if (_isWeaponPlayer)
		{
			_cartridge1stPerson.transform.localPosition += new Vector3(0.025f, 0, 0);
		}
		_cartridge3rdPerson.transform.localPosition += new Vector3(0.025f, 0, 0);

		CartgridgeSlidingStep++;

		if (_isWeaponPlayer)
		{
			if (PlayerMagazineAmmoCurrent == 0)
			{
				EjectCartridge();
			}
		}

		if (_isWeaponPlayer == false)
		{
			if (NPCmagazineAmmoCurrent == 0)
			{
				EjectCartridge();
			}
		}
	}

	private void EjectCartridge()
	{
		if (_isWeaponPlayer)
		{
			if (_playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
			{
				_ejectedCartridge = Instantiate(_cartridge1stPerson, FirstPersonWeaponModelInstance.transform);
			}
			else
			{
				_ejectedCartridge = Instantiate(_cartridge3rdPerson, ThirdPersonWeaponModelInstance.transform);
			}
		}
		
		if (_isWeaponPlayer == false)
		{
			_ejectedCartridge = Instantiate(_cartridge3rdPerson, gameObject.transform);
		}

		_ejectedCartridge.layer = LayerMask.NameToLayer("Default");

		foreach (Transform child in _ejectedCartridge.transform)
		{
			child.gameObject.layer = LayerMask.NameToLayer("Default");
		}

		_ejectedCartridge.transform.localPosition = _cartridgeOriginalPosition;
		_ejectedCartridge.transform.localPosition += new Vector3(0.025f * 5, 0, 0);

		if (_isWeaponPlayer)
		{
			_ejectedCartridge.transform.rotation = _cartridge1stPerson.transform.rotation;
		}

		if (_isWeaponPlayer == false)
		{
			_ejectedCartridge.transform.rotation = _cartridge3rdPerson.transform.rotation;
		}

		_ejectedCartridge.transform.SetParent(null);

		if (_isWeaponPlayer)
		{
			SceneManager.MoveGameObjectToScene(_ejectedCartridge, SceneManager.GetSceneAt(1));
		}

		_ejectedCartridge.AddComponent<BoxCollider>();
		_ejectedCartridge.AddComponent<Rigidbody>();

		if (_isWeaponPlayer)
		{
			_cartridge1stPerson.SetActive(false);
		}
		_cartridge3rdPerson.SetActive(false);

		_weaponAudioSource.PlayOneShot(_weaponSoundCartridgeEject);
	}

	private void RefillHarmonicaCartridge(int ammoToAdd)
	{
		int count = 0;

		if (_isWeaponPlayer)
		{
			count = Mathf.Min(ammoToAdd, PlayerMagazineAmmoMax);
		}

		if (_isWeaponPlayer)
		{
			_cartridge1stPerson.SetActive(true);
		}
		_cartridge3rdPerson.SetActive(true);

		if (_isWeaponPlayer)
		{
			for (int i = 0; i < PlayerMagazineAmmoMax; i++)
			{
				_bullets1stPerson[i].SetActive(false);
			
				_bullets3rdPerson[i].SetActive(false);
			}

			if (count == 5)
			{
				for (int i = 0; i < PlayerMagazineAmmoMax; i++)
				{
					if (_isWeaponPlayer)
					{
						_bullets3rdPerson[i].SetActive(true);
					}
					_bullets1stPerson[i].SetActive(true);
				}
			}
			else
			{
				for (int i = 0; i < PlayerMagazineAmmoCurrent; i++)
				{
					if (_isWeaponPlayer)
					{
						_bullets3rdPerson[i].SetActive(true);
					}
					_bullets1stPerson[i].SetActive(true);
				}
			}

			_cartridge1stPerson.transform.localPosition -= new Vector3(0.025f * CartgridgeSlidingStep, 0, 0);
		}

		if (_isWeaponPlayer == false)
		{
			for (int i = 0; i < NPCmagazineAmmoMax; i++)
			{
				_bullets3rdPerson[i].SetActive(false);
			}
		}

		_cartridge3rdPerson.transform.localPosition -= new Vector3(0.025f * CartgridgeSlidingStep, 0, 0);

		CartgridgeSlidingStep = 0;
	}

	protected override IEnumerator OnSpecificShootMechanics()
	{
		StartCoroutine(RevolverShootMechanism());

		HideUsedHarmonicaBullet();

		yield return null;
	}

	public override IEnumerator ReloadWeaponNPC()
	{
		//Coroutine animRoutine = StartCoroutine(_playerWeaponAnimationController.PrepareForReloadingWeapon(this, IsReloadingAnimationSingle, isSecondAnimation));

		_waitForAmmoRefillRevolver = 1.2f;
		
		yield return new WaitForSeconds(_waitForAmmoRefillPlayer);

		NPCmagazineAmmoCurrent += NPCmagazineAmmoMax;
		RefillHarmonicaCartridge(NPCmagazineAmmoMax);

		_weaponAudioSource.PlayOneShot(_weaponSoundCartridgeInsert);

		//yield return animRoutine;

		Debug.Log("Reloaded");
		yield return null;
	}

	public override IEnumerator ReloadWeaponPlayer(bool isSecondAnimation)
	{
		int ammoToAdd = Mathf.Min(PlayerAmmoReserve, PlayerMagazineAmmoMax - PlayerMagazineAmmoCurrent);
		var data = _playerResourcesAmmoManager.AmmoDictionary[PlayerWeaponAmmoType];

		Coroutine animRoutine = StartCoroutine(_playerWeaponAnimationController.PrepareForReloadingWeapon(this, IsReloadingAnimationSingle, isSecondAnimation));

		if (PlayerMagazineAmmoCurrent == 0)
		{
			_waitForAmmoRefillRevolver = 1.2f;
		}
		else
		{
			_waitForAmmoRefillRevolver = 3.8f;

			StartCoroutine(EjectCartridgeDuringLongReload());
		}

		yield return new WaitForSeconds(_waitForAmmoRefillPlayer);

		data.AmmoReserve -= ammoToAdd;
		_playerResourcesAmmoManager.AmmoDictionary[PlayerWeaponAmmoType] = data;
		PlayerMagazineAmmoCurrent += ammoToAdd;
		RefillHarmonicaCartridge(ammoToAdd);

		_playerResourcesAmmoManager.NotifyReserveAmmoChanged(PlayerWeaponAmmoType, data.AmmoReserve);
		_playerResourcesAmmoManager.NotifyMagazineAmmoChanged(WeaponName, PlayerWeaponAmmoType, PlayerMagazineAmmoCurrent);

		_weaponAudioSource.PlayOneShot(_weaponSoundCartridgeInsert);

		yield return animRoutine;

		Debug.Log("Reloaded");
		yield return null;
	}

	private IEnumerator EjectCartridgeDuringLongReload()
	{
		yield return new WaitForSeconds(1.25f);

		EjectCartridge();

		yield return null;
	}

	private IEnumerator RevolverShootMechanism()
	{
		float totalDuration = 0.12f; // Общий цикл анимации: 0.01 сек вверх + 0.01 сек вниз
		int shapeIndex = 0;

		float timer = 0f;
		while (timer < totalDuration)
		{
			// Вычисляем нормализованное время t от 0 до 1 для всего цикла
			float cycleT = Mathf.Clamp01(timer / totalDuration);

			// Если мы в первой половине цикла (от 0 до 0.5) — открываем барабан
			if (cycleT <= 0.5f)
			{
				// Растягиваем первую половину с [0..0.5] до [0..1]
				float openT = Mathf.Clamp01(cycleT / 0.5f);
				float weight = Mathf.Lerp(0f, 100f, openT);

				if (_isWeaponPlayer)
				{
					_revolver1stPersonGunMesh.SetBlendShapeWeight(shapeIndex, weight);
				}
				_revolver3rdPersonGunMesh.SetBlendShapeWeight(shapeIndex, weight);
			}
			else // Если во второй половине (от 0.5 до 1) — закрываем
			{
				// Сжимаем вторую половину с [0.5..1] до [0..1]
				float closeT = Mathf.Clamp01((cycleT - 0.5f) / 0.5f);
				float weight = Mathf.Lerp(100f, 0f, closeT);

				if (_isWeaponPlayer)
				{
					_revolver1stPersonGunMesh.SetBlendShapeWeight(shapeIndex, weight);
				}
				_revolver3rdPersonGunMesh.SetBlendShapeWeight(shapeIndex, weight);
			}

			timer += Time.deltaTime;
			yield return null;
		}

		// Гарантированное обнуление веса после завершения корутины,
		// чтобы избежать расхождений из-за точности чисел с плавающей запятой.
		if (_isWeaponPlayer)
		{
			_revolver1stPersonGunMesh.SetBlendShapeWeight(shapeIndex, 0f);
		}
		_revolver3rdPersonGunMesh.SetBlendShapeWeight(shapeIndex, 0f);
	}

	public override IEnumerator InspectWeaponAnimation()
	{
		throw new System.NotImplementedException();

		// revolver isnt inspected but given straigth away after Bistro fight tutorial
	}
}