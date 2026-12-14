using System.Collections;
using UnityEngine;

public class NPCweaponController : MonoBehaviour
{
	[SerializeField] private GameObject _NPCweaponGive;
	private GameObject _NPCweaponInstance;
	private WeaponAbstract _NPCweaponComponent;
	public Vector3 NPCWeaponSlotTransform { get; private set; }
	[SerializeField] private NPCweaponSlotTypes _weaponRestingSlotType;
	[SerializeField] private WeaponHandType _weaponHandType;
	[SerializeField] private float _attackCooldown;
	private GameObject _weaponRestingSlot;
	private NPCdetectionManager _NPCdetectionManager;
	private NPCstateMachineController _NPCstateMachineController;
	private IWeaponAnimationOuter _weaponAnimationOuter;
	private GameObject _weaponHandSlot;
	private TransferSkinnedMeshRendererArmatureBones _transferArmatureBones;
	private Transform _NPCweaponAttackPoint;
	private bool _isWeaponEquipped;
	private bool _wasWeaponDropped;
	private bool _isAttacking;
	private bool _isReloading;
	private Coroutine _currentWeaponAttackLoopRoutuine;

	public delegate void WeaponEquipHandler(NPCweaponSlotTypes slotType, WeaponHandType handType, WeaponAbstract weaponType);
	public event WeaponEquipHandler OnWeaponEquipBegin;
	public event WeaponEquipHandler OnWeaponUnequipBegin;

	public delegate void WeaponDroppedHandler();
	public event WeaponDroppedHandler OnWeaponDropped;

	public void Initialize(
		NPCstateMachineController NPCstateMachineController,
		NPCdetectionManager NPCdetectionManager,
		TransferSkinnedMeshRendererArmatureBones transferArmatureBones)
	{
		_NPCstateMachineController = NPCstateMachineController;
		_NPCdetectionManager = NPCdetectionManager;
		_transferArmatureBones = transferArmatureBones;
		_weaponAnimationOuter = GetComponent<NPCweaponAnimationController>();

		if (_weaponAnimationOuter == null)
		{
			Debug.LogError("IWeaponAnimationOuter component not found on NPC!");
			return;
		}

		_NPCweaponInstance = Instantiate(_NPCweaponGive);
		
		_NPCweaponComponent = _NPCweaponInstance.GetComponent<WeaponAbstract>();

		if (_NPCweaponComponent == null)
		{
			Debug.LogError("WeaponAbstract component not found on weapon instance!");
			return;
		}

		if (_weaponHandType == WeaponHandType.Right)
		{
			_weaponHandSlot = transform.Find("NPC_3Dmodel/ArmatureHitbox/Armature_Humanoid/Root/Spine/Arm.R/Forearm.R/Palm.R/WeaponSlot_Hand.R").gameObject;
		}
		else
		{
			_weaponHandSlot = transform.Find("NPC_3Dmodel/ArmatureHitbox/Armature_Humanoid/Root/Spine/Arm.L/Forearm.L/Palm.L/WeaponSlot_Hand.L").gameObject;
		}

		if (_weaponRestingSlotType == NPCweaponSlotTypes.Belt)
		{
			_weaponRestingSlot = transform.Find("NPC_3Dmodel/ArmatureHitbox/Armature_Humanoid/Root/WeaponSlot_Belt").gameObject;
		}
		if (_weaponRestingSlotType == NPCweaponSlotTypes.Chest)
		{
			_weaponRestingSlot = transform.Find("NPC_3Dmodel/ArmatureHitbox/Armature_Humanoid/Root/Spine/WeaponSlot_Chest").gameObject;
		}
		if (_weaponRestingSlotType == NPCweaponSlotTypes.Hand)
		{
			//_isWeaponEquipped = true;

			_weaponRestingSlot = _weaponHandSlot;
		}

		if (_NPCweaponComponent is WeaponEugenicAbstract)
		{
			TransferWeaponEugenicBones(_weaponHandType);
		}

		_NPCweaponAttackPoint = transform.Find("NPC_3Dmodel/ArmatureHitbox/Armature_Humanoid/Root/Spine");
		_NPCweaponAttackPoint.rotation = Quaternion.Euler(0f, 90f, 0f);

		_NPCweaponComponent.InstantiateWeaponNPC(
			_weaponRestingSlot.transform,
			_NPCweaponAttackPoint,
			_weaponHandType,
			gameObject,
			_weaponAnimationOuter);

		if (_NPCweaponComponent is WeaponRangedAbstract && _weaponRestingSlotType == NPCweaponSlotTypes.Belt)
		{
			_NPCweaponInstance.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
		}
		else
		{
			_NPCweaponInstance.transform.localRotation = Quaternion.identity;
		}

		_NPCstateMachineController.OnNewNPCstate += ChangeWeaponState;
	}

	private void ChangeWeaponState(NPCstateTypes newNPCstateType)
	{
		if (newNPCstateType == NPCstateTypes.Alarmed)
		{
			if (!_isWeaponEquipped /*|| _weaponRestingSlotType != NPCweaponSlotTypes.Hand*/)
			{
				EqiupWeaponBegin();
			}
		}

		if (newNPCstateType == NPCstateTypes.Dying || newNPCstateType == NPCstateTypes.Dead ||
			newNPCstateType == NPCstateTypes.Dizzy || newNPCstateType == NPCstateTypes.Unconscious)
		{
			if (/*_isWeaponEquipped && */!_wasWeaponDropped)
			{
				if (_NPCweaponComponent is not WeaponEugenicAbstract)
				{
					DropWeapon();
				}
				else
				{

				}
			}
		}

		if (newNPCstateType == NPCstateTypes.Attacking)
		{
			if (_isAttacking == false)
			{
				StartAttackWeapon();
			}
		}
	}

	private void EqiupWeaponBegin()
	{
		_isWeaponEquipped = true;

		OnWeaponEquipBegin(_weaponRestingSlotType, _weaponHandType, _NPCweaponComponent);
	}

	public void EquipWeaponEnded()
	{
		_NPCstateMachineController.SetNPCState(NPCstateTypes.Attacking);
	}

	public void PlaceWeaponInHand()
	{
		_NPCweaponInstance.transform.SetParent(_weaponHandSlot.transform, false);

		_NPCweaponInstance.transform.localRotation = Quaternion.identity;
	}


	private void StartAttackWeapon()
	{
		//Debug.Log("START!!!");

		if (_currentWeaponAttackLoopRoutuine == null)
		{
			_currentWeaponAttackLoopRoutuine = StartCoroutine(WeaponLoopAttackRoutuine());
		}
	}

	private void StopAttackWeapon()
	{
		if (_currentWeaponAttackLoopRoutuine != null)
		{
			
			StopCoroutine(_currentWeaponAttackLoopRoutuine);
			_currentWeaponAttackLoopRoutuine = null;
		}
	}

	private IEnumerator WeaponLoopAttackRoutuine()
	{
		while (true)
		{
			//
			//Debug.Log("START CORUTUINE!!!!");
			//Debug.Log(1);
			if (_NPCweaponComponent.IsWeaponAttacking == false)
			{
				_NPCweaponComponent.WeaponNPCattack();
			}

			yield return new WaitForSeconds(_attackCooldown);

			yield return null;
		}
	}

	private void ReloadRangedWeapon()
	{

	}

	private void DropWeapon()
	{
		StopAttackWeapon();
		_NPCweaponComponent.OnStopUsingNPCweapon();
		OnWeaponDropped?.Invoke();

		_wasWeaponDropped = true;

		_NPCweaponInstance.transform.SetParent(null);

		Rigidbody firstRigidbody = null;

		foreach (var renderer in _NPCweaponInstance.GetComponentsInChildren<Renderer>(true))
		{
			if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
			{
				if (firstRigidbody == null)
					firstRigidbody = renderer.gameObject.AddComponent<Rigidbody>();

				var meshCollider = renderer.gameObject.AddComponent<MeshCollider>();
				meshCollider.convex = true;
			}
		}
	}

	private void TransferWeaponEugenicBones(WeaponHandType weaponHand)
	{
		GameObject eugenicArmature = null;
		SkinnedMeshRenderer eugenicSkinnedMesh = null;

		GameObject deleteOtherHandEugenicArmature = null;
		GameObject deleteOtherHandEugenicSkinnedMesh = null;

		if (weaponHand == WeaponHandType.Right)
		{
			eugenicArmature = _NPCweaponInstance.transform.Find("Armature.R").gameObject;
			eugenicSkinnedMesh = _NPCweaponInstance.transform.Find("Eugenic.R").GetComponent<SkinnedMeshRenderer>();
		}
		else
		{
			eugenicArmature = _NPCweaponInstance.transform.Find("Armature.L").gameObject;
			eugenicSkinnedMesh = _NPCweaponInstance.transform.Find("Eugenic.L").GetComponent<SkinnedMeshRenderer>();
		}

		_transferArmatureBones.TransferWeaponEugenicBones(eugenicArmature, eugenicSkinnedMesh, weaponHand);
		
		if (weaponHand == WeaponHandType.Right)
		{
			deleteOtherHandEugenicSkinnedMesh = _NPCweaponInstance.transform.Find("Armature.L").gameObject;
			deleteOtherHandEugenicArmature = _NPCweaponInstance.transform.Find("Eugenic.L").gameObject;

			Destroy(deleteOtherHandEugenicArmature);
			Destroy(deleteOtherHandEugenicSkinnedMesh);
		}
		else
		{
			deleteOtherHandEugenicSkinnedMesh = _NPCweaponInstance.transform.Find("Armature.R").gameObject;
			deleteOtherHandEugenicArmature = _NPCweaponInstance.transform.Find("Eugenic.R").gameObject;

			Destroy(deleteOtherHandEugenicArmature);
			Destroy(deleteOtherHandEugenicSkinnedMesh);
		}
	}
}