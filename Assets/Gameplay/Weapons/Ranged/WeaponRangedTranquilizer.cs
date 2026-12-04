using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponRangedTranquilizer : WeaponRangedAbstract
{
	public override PlayerWeaponNames WeaponName => PlayerWeaponNames.Tranquilizer;
	public override WeaponTypes WeaponType => WeaponTypes.Ranged;
	public override AmmoTypes PlayerWeaponAmmoType => AmmoTypes.AmmoTranquilizerDart;
	public override bool IsWeaponAuto => false;
	public override float WeaponAttackSpeedRate => 0.3f;
	protected override float _waitForAmmoRefillNPC => 1.875f;

	public override bool IsReloadingAnimationSingle => true;
	public override float WeaponRange => 100;
	public override bool LeavesBulletHole => false;
	protected override float _waitForAmmoRefillPlayer => 1.875f;
	public override int NPCmagazineAmmoMax => 5;

	public override float TimeBetweenAbilityToAttack => throw new System.NotImplementedException();

	private GameObject _loadingGate1stPerson;
	private GameObject _loadingGate3rdPerson;

	private Quaternion _loadingGateOriginalRotation;

	private GameObject _dart1stPerson;
	private GameObject _dart3rdPerson;

	protected override void InitializeWeaponRangedPlayer()
	{
		_loadingGate1stPerson = FirstPersonWeaponModelInstance.transform.Find("LoadingGate").gameObject;
		_loadingGate3rdPerson = ThirdPersonWeaponModelInstance.transform.Find("LoadingGate").gameObject;

		_loadingGateOriginalRotation = _loadingGate1stPerson.transform.localRotation;

		_dart1stPerson = _loadingGate1stPerson.transform.Find("Dart").gameObject;
		_dart3rdPerson = _loadingGate3rdPerson.transform.Find("Dart").gameObject;
	}

	protected override void InitializeWeaponRangedNPC()
	{

	}

	public override IEnumerator ReloadWeaponPlayer(bool isSecondAnimation)
	{
		int ammoToAdd = 1;
		var data = _playerResourcesAmmoManager.AmmoDictionary[PlayerWeaponAmmoType];

		Coroutine animRoutine = StartCoroutine(_playerWeaponAnimationController.PrepareForReloadingWeapon(this, IsReloadingAnimationSingle, isSecondAnimation));

		StartCoroutine(LoadingGateAnimation());
		StartCoroutine(LoadTranquilizerDart());

		yield return new WaitForSeconds(_waitForAmmoRefillPlayer);

		data.AmmoReserve -= ammoToAdd;
		_playerResourcesAmmoManager.AmmoDictionary[PlayerWeaponAmmoType] = data;
		PlayerMagazineAmmoCurrent += ammoToAdd;

		_playerResourcesAmmoManager.NotifyReserveAmmoChanged(PlayerWeaponAmmoType, data.AmmoReserve);
		_playerResourcesAmmoManager.NotifyMagazineAmmoChanged(WeaponName, PlayerWeaponAmmoType, PlayerMagazineAmmoCurrent);

		yield return animRoutine;

		Debug.Log("Reloaded");
		yield return null;
	}

	private IEnumerator LoadingGateAnimation()
	{
		_dart1stPerson.SetActive(false);
		_dart3rdPerson.SetActive(false);

		yield return new WaitForSeconds(0.83f);

		float elapsed = 0f;
		Quaternion startRotation1st = _loadingGate1stPerson.transform.localRotation;
		Quaternion startRotation3rd = _loadingGate3rdPerson.transform.localRotation;
		Quaternion targetRotation1st = startRotation1st * Quaternion.Euler(0, 30, 0);
		Quaternion targetRotation3rd = startRotation3rd * Quaternion.Euler(0, 30, 0);
		while (elapsed < 0.525f)
		{
			float t = elapsed / 0.525f;
			_loadingGate1stPerson.transform.localRotation = Quaternion.Slerp(startRotation1st, targetRotation1st, t);
			_loadingGate3rdPerson.transform.localRotation = Quaternion.Slerp(startRotation3rd, targetRotation3rd, t);
			elapsed += Time.deltaTime;
			yield return null;
		}
		_loadingGate1stPerson.transform.localRotation = targetRotation1st;
		_loadingGate3rdPerson.transform.localRotation = targetRotation3rd;

		yield return new WaitForSeconds(0.93f);

		elapsed = 0f;
		Quaternion backTargetRotation1st = startRotation1st;
		Quaternion backTargetRotation3rd = startRotation3rd;
		while (elapsed < 0.208f)
		{
			float t = elapsed / 0.208f;
			_loadingGate1stPerson.transform.localRotation = Quaternion.Slerp(targetRotation1st, backTargetRotation1st, t);
			_loadingGate3rdPerson.transform.localRotation = Quaternion.Slerp(targetRotation3rd, backTargetRotation3rd, t);
			elapsed += Time.deltaTime;
			yield return null;
		}
		_loadingGate1stPerson.transform.localRotation = backTargetRotation1st;
		_loadingGate3rdPerson.transform.localRotation = backTargetRotation3rd;
	}

	private IEnumerator LoadTranquilizerDart()
	{
		_dart1stPerson.SetActive(false);
		_dart3rdPerson.SetActive(false);

		yield return new WaitForSeconds(3.33f);

		_dart1stPerson.SetActive(true);
		_dart3rdPerson.SetActive(true);
	}

	public override IEnumerator InspectWeaponAnimation()
	{
		throw new System.NotImplementedException();
	}

	protected override IEnumerator OnSpecificShootMechanics()
	{
		HashSet<NPCstateMachineController> dizziedTargets = new HashSet<NPCstateMachineController>();

		RaycastHit[] hits = Physics.RaycastAll(WeaponRangedShootPoint.transform.position, WeaponRangedShootPoint.transform.forward, WeaponRange);
		System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

		foreach (var hit in hits)
		{
			// 1. Сначала проверяем слой через маску (как в ProcessDamage)
			if (((1 << hit.collider.gameObject.layer) & _layersToDamage) != 0)
			{
				// 2. Ищем контроллер ВВЕРХ по иерархии (как в ProcessDamage)
				NPCstateMachineController NPCstateMachineController = hit.transform.GetComponentInParent<NPCstateMachineController>();

				if (NPCstateMachineController != null)
				{
					if (!dizziedTargets.Contains(NPCstateMachineController))
					{
						dizziedTargets.Add(NPCstateMachineController);
						NPCstateMachineController.SetNPCState(NPCstateTypes.Dizzy);
						// break; // Раскомментируй, если нужно усыплять только первого NPC
					}
				}
				else
				{
					// 3. Если контроллера нет, проверяем имена слоев (стены)
					string layerName = LayerMask.LayerToName(hit.transform.gameObject.layer);

					if (layerName == "Default" || layerName == "Outline")
					{
						yield break;
					}
				}
			}
		}

		yield return null;
	}


	public override void OnHideWeaponPlayer()
	{
		_loadingGate1stPerson.transform.localRotation = _loadingGateOriginalRotation;
		_loadingGate1stPerson.transform.localRotation = _loadingGateOriginalRotation;
	}
}
