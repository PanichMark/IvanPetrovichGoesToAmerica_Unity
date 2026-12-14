using UnityEngine;
using System.Collections;


public abstract class WeaponEugenicAbstract : WeaponAbstract
{
	public abstract int ManaCost {  get; }
	protected GameObject _eugenicSourcePoint;
	protected GameObject _eugenicAttackDirection;

	protected PlayerManaController _playerResourcesManaManager;
	protected Coroutine _currentWeaponPlayerEugenicAttackRoutine;

	protected GameObject _eugenicEffectRightHand;
	protected GameObject _eugenicEffectLeftHand;
	protected GameObject _eugenicBottle;
	protected GameObject _eugenicBottleCap;

	[SerializeField] protected GameObject _VFXeffect;
	[SerializeField] protected Material _materialStatic;
	[SerializeField] protected Material _materialAnimated;
	private SkinnedMeshRenderer _eugenicVFxmeshRenderer1stPersonRight;
	private SkinnedMeshRenderer _eugenicVFxmeshRenderer1stPersonLeft;

	protected SkinnedMeshRenderer _eugenicVFxmeshRenderer3rdPersonRight;
	protected SkinnedMeshRenderer _eugenicVFxmeshRenderer3rdPersonLeft;
	protected Transform _VFXspawnPoint;
	protected GameObject _vfxInstanceAttack;

	protected GameObject _vfxInstanceInspectRight;
	protected GameObject _vfxInstanceInspectLeft;

	public override void InitializeWeaponPlayer()
	{
		_eugenicAttackDirection = ServiceLocator.Resolve(ServiceLocatorPlayerGameObjectsEnum.Player);
		_eugenicSourcePoint = ServiceLocator.Resolve(ServiceLocatorPlayerGameObjectsEnum.PlayerCamera);

		_playerResourcesManaManager = ServiceLocator.Resolve<PlayerManaController>();

		_eugenicVFxmeshRenderer1stPersonRight = FirstPersonWeaponModelInstance.transform.Find("Eugenic.R").GetComponent<SkinnedMeshRenderer>();
		_eugenicVFxmeshRenderer1stPersonLeft = FirstPersonWeaponModelInstance.transform.Find("Eugenic.L").GetComponent<SkinnedMeshRenderer>();
		_eugenicVFxmeshRenderer3rdPersonRight = ThirdPersonWeaponModelInstance.transform.Find("Eugenic.R").GetComponent<SkinnedMeshRenderer>();
		_eugenicVFxmeshRenderer3rdPersonLeft = ThirdPersonWeaponModelInstance.transform.Find("Eugenic.L").GetComponent<SkinnedMeshRenderer>();

		InitializeWeaponEugenicPlayer();
	}

	public override void InitializeWeaponNPC(Transform NPCweaponRangedShootPoint)
	{
		_eugenicAttackDirection = NPCweaponRangedShootPoint.gameObject;
		_eugenicSourcePoint = NPCweaponRangedShootPoint.gameObject;

		_eugenicVFxmeshRenderer3rdPersonRight = gameObject.transform.Find("Eugenic.R").GetComponent<SkinnedMeshRenderer>();
		_eugenicVFxmeshRenderer3rdPersonLeft = gameObject.transform.Find("Eugenic.L").GetComponent<SkinnedMeshRenderer>();

		InitializeWeaponEugenicNPC();
	}


	public override void WeaponPlayerAttack()
	{
		if (_playerResourcesManaManager.CurrentPlayerMana >= ManaCost)
		{
			if (IsWeaponAttacking)
			{
				Debug.Log("Already attacking eugenic");
				return;
			}

			if (IsWeaponAuto)
			{
				IsWeaponAttacking = true;
				StartAutoAttackingWeaponPlayer();
			}
			else
			{
				IsWeaponAttacking = true;
				Debug.Log("ATTACK 11111");
				StartCoroutine(SingleEugenicAttackPlayer());
			}
		}

	}

	public override void WeaponNPCattack()
	{
		
		//Debug.Log(NPCmagazineAmmoCurrent);
		if (IsWeaponAttacking == false)
		{
			IsWeaponAttacking = true;
			StartCoroutine(SingleEugenicAttackNPC());
			//Debug.Log("TRY COURUTINE");
		}
	}


	public override void StartAutoAttackingWeaponPlayer()
	{
		//Debug.Log("SART!!!");

		if (IsWeaponPlayerAutoAttacking) return;
		IsWeaponPlayerAutoAttacking = true;


		if (WeaponHandType == WeaponHandType.Right)
		{
			_eugenicVFxmeshRenderer1stPersonRight.material = _materialStatic;
		}
		else
		{
			_eugenicVFxmeshRenderer1stPersonLeft.material = _materialStatic;
		}


		if (WeaponHandType == WeaponHandType.Right)
		{
			_eugenicVFxmeshRenderer3rdPersonRight.material = _materialStatic;
		}
		else
		{
			_eugenicVFxmeshRenderer3rdPersonLeft.material = _materialStatic;
		}

		//Debug.Log(_currentWeaponPlayerAutoAttackCourutine);
		if (_currentWeaponPlayerAutoAttackCourutine == null)
		{
			//Debug.Log("SART!!!");
			_currentWeaponPlayerAutoAttackCourutine = StartCoroutine(AutoAttackWeaponPlayerCourutine());
		}
	}

	public override void StopAutoAttackingWeaponPlayer()
	{
		if (WeaponHandType == WeaponHandType.Right)
		{
			_eugenicVFxmeshRenderer1stPersonRight.material = _materialAnimated;
		}
		else
		{
			_eugenicVFxmeshRenderer1stPersonLeft.material = _materialAnimated;
		}


		if (WeaponHandType == WeaponHandType.Right)
		{
			_eugenicVFxmeshRenderer3rdPersonRight.material = _materialAnimated;
		}
		else
		{
			_eugenicVFxmeshRenderer3rdPersonLeft.material = _materialAnimated;
		}


		IsWeaponPlayerAutoAttacking = false;
		if (_currentWeaponPlayerAutoAttackCourutine != null)
		{
			StartCoroutine(StopEugenucAudioWithDelay());
			//TurnEugenicVFXOff();
			IsWeaponAttacking = false;
			StopCoroutine(_currentWeaponPlayerAutoAttackCourutine);
			_currentWeaponPlayerAutoAttackCourutine = null;
		}
	}

	private IEnumerator StopEugenucAudioWithDelay()
	{
		yield return new WaitForSeconds(0.3f);
		_weaponAudioSource.Stop();
		yield return null;
	}

	public abstract void TurnEugenicVFXOff();

	public override IEnumerator AutoAttackWeaponPlayerCourutine()
	{
		while (true)
		{

			//Debug.Log("sdverbesfrbegh");
			if (!IsWeaponPlayerAutoAttacking)
			{

				//isPlayerWeaponAttacking = false;
				

				break;
			}

			StartCoroutine(SingleEugenicAttackPlayer());

			yield return new WaitForSeconds(WeaponAttackSpeedRate);

			if (_playerResourcesManaManager.CurrentPlayerMana <= 0)
			{
				IsWeaponPlayerAutoAttacking = false;

				//isPlayerWeaponAttacking = false;
				

				break;
			}
		}
		_currentWeaponPlayerAutoAttackCourutine = null;

	
	}

	protected virtual IEnumerator SingleEugenicAttackPlayer()
	{
		yield return null;
	}

	protected virtual IEnumerator SingleEugenicAttackNPC()
	{
		yield return null;
	}

	protected abstract void InitializeWeaponEugenicPlayer();

	protected abstract void InitializeWeaponEugenicNPC();





	public void SetUpEugenicWeaponInspect()
	{
		_eugenicEffectRightHand = transform.Find("Eugenic.R").gameObject;
		_eugenicEffectLeftHand = transform.Find("Eugenic.L").gameObject;
		_eugenicBottle = transform.Find("Armature.R/Root/Spine/Arm.R/Forearm.R/Palm.R/WeaponSlot_Hand.R/EugenicBottle").gameObject;
		_eugenicBottleCap = transform.Find("Armature.R/Root/Spine/Arm.R/Forearm.R/Palm.R/WeaponSlot_Hand.R/EugenicBottle/EugenicBottleCap").gameObject;
		//Debug.Log(_eugenicBottleCap);
		_eugenicEffectRightHand.SetActive(false);
		_eugenicEffectLeftHand.SetActive(false);

		_eugenicBottle.transform.SetParent(_firstPersonRightHandWeaponSlotTransform, false);
		_eugenicBottle.gameObject.SetActive(true);

		_eugenicVFxmeshRenderer1stPersonRight = gameObject.transform.Find("Eugenic.R").GetComponent<SkinnedMeshRenderer>();
		_eugenicVFxmeshRenderer1stPersonLeft = gameObject.transform.Find("Eugenic.L").GetComponent<SkinnedMeshRenderer>();
	}

	public override void StartWeaponInspectAnimation()
	{
		_playerWeaponAnimationController.AnimationInspectWeapon(this);
	}

	public void DestoryAllInspectedEugenicStuff()
	{
		Destroy(_eugenicEffectRightHand);
		Destroy(_eugenicEffectLeftHand);
		Destroy(_eugenicBottle);
		Destroy(_eugenicBottleCap);

		Destroy(gameObject);

		_playerWeaponAnimationController.TurnLayer1stInspectWeaponOff();
	}

	public void ShowEugenicInspectEverything()
	{
		_vfxInstanceInspectRight = Instantiate(_VFXeffect);
		_vfxInstanceInspectRight.transform.SetParent(_firstPersonRightHandWeaponSlotTransform, false);
		_vfxInstanceInspectRight.layer = LayerMask.NameToLayer("FirstPerson");

		_vfxInstanceInspectLeft = Instantiate(_VFXeffect);
		_vfxInstanceInspectLeft.transform.SetParent(_firstPersonLeftHandWeaponSlotTransform, false);
		_vfxInstanceInspectLeft.layer = LayerMask.NameToLayer("FirstPerson");

		_eugenicEffectRightHand.SetActive(true);
		_eugenicEffectLeftHand.SetActive(true);

		_eugenicBottle.SetActive(false);

		_eugenicVFxmeshRenderer1stPersonRight.material = _materialStatic;
		_eugenicVFxmeshRenderer1stPersonLeft.material = _materialStatic;

		ChangeEugenicInspectVFXtransform();
	}

	public void HideEugenicInspectVFX()
	{
		Destroy(_vfxInstanceInspectRight);
		Destroy(_vfxInstanceInspectLeft);
	}

	public void HideEugenicBottleCap()
	{
		//Debug.Log(_eugenicBottleCap);
		_eugenicBottleCap.SetActive(false);

	}

	protected abstract void ChangeEugenicInspectVFXtransform();
}