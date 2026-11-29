using UnityEngine;

public class MissionStepActionRegistrationUnlockPlayerWeapon : MonoBehaviour, IMissionStepAction
{
	[SerializeField] private MissionStep _linkedMissionStep;
	[SerializeField] private bool _unlockWeapon;
	[SerializeField] GameObject _affectedWeapon;
	private PlayerWeaponController _playerWeaponController;

	void Start()
	{
		_linkedMissionStep.RegisterAction(this);

		_playerWeaponController = ServiceLocator.Resolve<PlayerWeaponController>();

	}

	public void PerformAction()
	{
		if (_unlockWeapon)
		{
			_playerWeaponController.UnlockWeapon(_affectedWeapon);
		}
		else
		{
			//TODO make function to REMOVE player Weapon
		}
	}
}