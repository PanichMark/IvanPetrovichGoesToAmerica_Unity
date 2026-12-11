using UnityEngine;

public class InteractionObjectLootWeapon : InteractionObjectLootAbstract
{
	[SerializeField] Sprite _lootObjectIcon;
	public override Sprite LootObjectIcon => _lootObjectIcon;

	[SerializeField] private GameObject _weapon;
	[SerializeField] private WeaponEugenicAbstract _weaponEugenic;
	[SerializeField] private InteractionObjectNote _noteObject;

	private PlayerWeaponController _playerWeaponController;
	[SerializeField] private CutsceneController _cutsceneController;

	protected override bool _shouldShowGainedItem => false;

	public override void Interact()
	{
		base.Interact();
		Debug.Log($"You picked up {InteractionObjectNameUI}");
		_playerWeaponController.UnlockWeapon(_weapon);
	}

	public override void InteractAfterDialogueOrCutscene()
	{
		base.InteractAfterDialogueOrCutscene();
		Debug.Log($"You picked up {InteractionObjectNameUI}");
		_playerWeaponController.UnlockWeapon(_weapon);
	}

	protected override void SetLootTurnOffAfterLooted()
	{
		_collider.enabled = false;
		foreach (Transform child in transform)
			child.gameObject.SetActive(false);
	}

	protected override void OnAfterLooted()
	{
		if (_noteObject != null)
		{
			_noteObject.Interact();
		}

		if (_cutsceneController != null)
		{
			_cutsceneController.TriggerCutscene(_weapon);
		}
	}

	protected override void InitializeLootObject()
	{
		_playerWeaponController = ServiceLocator.Resolve<PlayerWeaponController>();

		var weaponComponent = _weapon.GetComponent<WeaponAbstract>();
		LootObjectIcon = weaponComponent.WeaponIconBig;

		_weaponEugenic = _weapon.GetComponent<WeaponEugenicAbstract>();
		//Debug.Log(_weaponEugenic);
	}

	public void EugenicDestoryAllInspectedEugenicStuff()
	{
		if (_weaponEugenic != null)
		{
			_weaponEugenic.DestoryAllInspectedEugenicStuff();
		}
	}

	public void EugenicShowEugenicInspectEverything()
	{
		if (_weaponEugenic != null)
		{
			_weaponEugenic.ShowEugenicInspectEverything();
		}
	}

	public void EugenicHideEugenicInspectVFX()
	{
		if (_weaponEugenic != null)
		{
			_weaponEugenic.HideEugenicInspectVFX();
		}
	}

	public void EugenicHideEugenicBottleCap()
	{
		//Debug.Log(0000);
		if (_weaponEugenic != null)
		{
			_weaponEugenic.HideEugenicBottleCap();

		}
	}
}