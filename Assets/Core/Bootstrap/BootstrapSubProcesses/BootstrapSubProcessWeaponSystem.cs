using System.Collections;
using UnityEngine;

public class BootstrapSubProcessWeaponSystem
{
	private BootstrapSubProcessScenesSystem _bootstrapSubProcessSceneSystem;
	private BootstrapSubProcessMenuSystem _bootstrapSubProcessMenuSystem;
	private BootstrapSubProcessPlayerSystems _bootstrapSubProcessPlayerSystems;
	private BootstrapSubProcessInteractionSystem _bootstrapSubProcessInteractionSystem;

	private Bootstrap _bootstrap;
	private GameController _gameController;
	private IInputDevice _inputDevice;
	private LocalizationManager _localizationManager;
	private PlayerWeaponsGameData _playerWeaponsData;

	private GameObject _GameObjectBootstrapWeaponSystem;
	private GameObject _gameObjectPlayerCamera;
	public PlayerWeaponController WeaponController { get; private set; }
	private GameObject _gameObjectFirstPersonRightHandWeaponSlot;
	private GameObject _gameObjectFirstPersonLeftHandWeaponSlot;
	private GameObject _gameObjectThirdPersonRightHandWeaponSlot;
	private GameObject _gameObjectThirdPersonLeftHandWeaponSlot;

	public PlayerWeaponAmmoController PlayerResourcesAmmoManager { get; private set; }

	private IMenuWeaponWheelController _weaponWheelMenuController;

	private PlayerWeaponAnimationController _weaponAnimationController;

	private PlayerWeaponFirstPersonRenderer _weaponFirstPersonRender;

	private PlayerLegKickAttackController _legKickAttackController;
	private GameObject _gameObjectPlayer;

	private HUDweaponsController _HUDweaponController;

	public BootstrapSubProcessWeaponSystem(
		Bootstrap bootstrap,
		GameController gameController,
		IInputDevice inputDevice,
		LocalizationManager localizationManager,
		GameObject playerGameObject,
		GameObject playerCamera,
		BootstrapSubProcessScenesSystem bootstrapSubProcessSceneSystem,
		BootstrapSubProcessMenuSystem bootstrapSubProcessMenuSystem,
		BootstrapSubProcessPlayerSystems bootstrapSubProcessPlayerSystems,
		BootstrapSubProcessInteractionSystem bootstrapSubSystemInteraction)
	{
		_bootstrap = bootstrap;
		_gameController = gameController;
		_inputDevice = inputDevice;
		_localizationManager = localizationManager;
		_gameObjectPlayerCamera = playerCamera;
		_bootstrapSubProcessSceneSystem = bootstrapSubProcessSceneSystem;
		_bootstrapSubProcessMenuSystem = bootstrapSubProcessMenuSystem;
		_bootstrapSubProcessPlayerSystems = bootstrapSubProcessPlayerSystems;
		_bootstrapSubProcessInteractionSystem = bootstrapSubSystemInteraction;
		_gameObjectPlayer = playerGameObject;
		_playerWeaponsData = bootstrap.GameData.PlayerWeapons;
	}

	public IEnumerator Initialize()
	{
		_GameObjectBootstrapWeaponSystem = new GameObject("Bootstrap_WeaponSystem");

		WeaponController = _GameObjectBootstrapWeaponSystem.AddComponent<PlayerWeaponController>();

		PlayerResourcesAmmoManager = _GameObjectBootstrapWeaponSystem.AddComponent<PlayerWeaponAmmoController>();
		//_weaponWheelMenuController = _GameObjectBootstrapWeaponSystem.AddComponent<WeaponWheelMenuController2D>();

		_weaponAnimationController = _GameObjectBootstrapWeaponSystem.AddComponent<PlayerWeaponAnimationController>();
		_weaponFirstPersonRender = _GameObjectBootstrapWeaponSystem.AddComponent<PlayerWeaponFirstPersonRenderer>();
		_legKickAttackController = _GameObjectBootstrapWeaponSystem.AddComponent<PlayerLegKickAttackController>();
		_HUDweaponController = _GameObjectBootstrapWeaponSystem.AddComponent<HUDweaponsController>();

		_gameObjectFirstPersonRightHandWeaponSlot = _bootstrap.FindDeepGameObject(_gameObjectPlayerCamera, "WeaponSlot_Hand.R");
		_gameObjectFirstPersonLeftHandWeaponSlot = _bootstrap.FindDeepGameObject(_gameObjectPlayerCamera, "WeaponSlot_Hand.L");
		_gameObjectThirdPersonRightHandWeaponSlot = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "WeaponSlot_Hand.R");
		_gameObjectThirdPersonLeftHandWeaponSlot = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "WeaponSlot_Hand.L");

		PlayerResourcesAmmoManager.Initialize();

		WeaponController.Initialize(
			_bootstrap,
			_gameController,
			_inputDevice,
			_bootstrapSubProcessMenuSystem.MenuManager,
			_bootstrapSubProcessPlayerSystems.PlayerBehaviour,
			_bootstrapSubProcessPlayerSystems.PlayerResourcesManaManager,
			_bootstrapSubProcessMenuSystem.HUDhealthAndManaController,
			PlayerResourcesAmmoManager,
			_bootstrapSubProcessInteractionSystem.InteractionController,
			_playerWeaponsData);

		_legKickAttackController.Initialize(
		_bootstrap,
		_inputDevice,
		_bootstrapSubProcessPlayerSystems.PlayerMovementController,
		_bootstrapSubProcessPlayerSystems.PlayerMovementStateMachineController,
		_gameObjectPlayer,
		WeaponController);

		/*
		_weaponWheelMenuController.Initialize(
		_bootstrap,
		_inputDevice,
		_localizationManager,
		_bootstrapSubProcessMenuSystem.MenuManager,
		_bootstrapSubProcessPlayerSystems.PlayerBehaviour,
		_bootstrapSubProcessInteractionSystem.InteractionController,
		PlayerResourcesAmmoManager,
		WeaponController,
		_bootstrapSubProcessMenuSystem.CanvasMenuWeaponWheel,
		_bootstrapSubProcessMenuSystem.ViewModelWeaponWheel,
		_bootstrap.GameObjectPlayerCamera);
		*/
		
		_weaponAnimationController.Initialize(
			_bootstrap,
			_gameController,
			_bootstrapSubProcessPlayerSystems.PlayerBehaviour,
			_bootstrapSubProcessPlayerSystems.PlayerCameraController,
			_bootstrapSubProcessPlayerSystems.PlayerCameraStateMachineController,
			_bootstrapSubProcessInteractionSystem.InteractionController,
			WeaponController,
			_legKickAttackController,
			_bootstrapSubProcessPlayerSystems.TransferBonesFirstPerson,
			_bootstrapSubProcessPlayerSystems.TransferBonesThirdPerson,
			_gameObjectPlayer,
			_gameObjectPlayerCamera);

		_weaponFirstPersonRender.Initialize(
			_bootstrapSubProcessSceneSystem.GameSceneManager,
			_bootstrapSubProcessPlayerSystems.PlayerCameraStateMachineController,
			_bootstrapSubProcessInteractionSystem.InteractionController,
			WeaponController,
			_weaponAnimationController,
			_bootstrapSubProcessPlayerSystems.GameObjectPlayerFirstPersonHandRight,
			_bootstrapSubProcessPlayerSystems.GameObjectPlayerFirstPersonHandLeft,
			_bootstrapSubProcessPlayerSystems.GameObjectPlayerThirdPersonHandRight,
			_bootstrapSubProcessPlayerSystems.GameObjectPlayerThirdPersonHandLeft);

		_HUDweaponController.Initialize(
			_gameController,
			_bootstrapSubProcessSceneSystem.GameSceneManager,
			_bootstrapSubProcessMenuSystem.MenuManager,
			_bootstrapSubProcessMenuSystem.PauseSubMenuSettingsSectionGeneralController,
			_bootstrapSubProcessPlayerSystems.PlayerBehaviour,
			WeaponController,
			PlayerResourcesAmmoManager,
			_bootstrapSubProcessInteractionSystem.InteractionController,
			_bootstrapSubProcessMenuSystem.CanvasHUDammo,
			_bootstrapSubProcessMenuSystem.ViewModelHUDAmmo);

		ServiceLocator.Register<PlayerWeaponAmmoController>(PlayerResourcesAmmoManager);
		ServiceLocator.Register<PlayerWeaponController>(WeaponController);
		ServiceLocator.Register<PlayerWeaponAnimationController>(_weaponAnimationController);
		ServiceLocator.Register<PlayerWeaponFirstPersonRenderer>(_weaponFirstPersonRender);
		ServiceLocator.Register<HUDweaponsController>(_HUDweaponController);

		ServiceLocator.Register(ServiceLocatorPlayerGameObjectsEnum.PlayerWeaponSlotFirstPersonLeftHand, _gameObjectFirstPersonLeftHandWeaponSlot);
		ServiceLocator.Register(ServiceLocatorPlayerGameObjectsEnum.PlayerWeaponSlotFirstPersonRightHand, _gameObjectFirstPersonRightHandWeaponSlot);
		ServiceLocator.Register(ServiceLocatorPlayerGameObjectsEnum.PlayerWeaponSlotThirdPersonLeftHand, _gameObjectThirdPersonLeftHandWeaponSlot);
		ServiceLocator.Register(ServiceLocatorPlayerGameObjectsEnum.PlayerWeaponSlotThirdPersonRightHand, _gameObjectThirdPersonRightHandWeaponSlot);

		yield break;
	}

	public void ChangeWeaponWheelType(MenuWeaponWheelTypes weaponWheelMenuTypes)
	{
		if ((weaponWheelMenuTypes == MenuWeaponWheelTypes._2D) && !(_weaponWheelMenuController is MenuWeaponWheelController2D))
		{
			if (_weaponWheelMenuController != null)
			{
				Object.Destroy(_weaponWheelMenuController as Component);
			}

			_weaponWheelMenuController = _GameObjectBootstrapWeaponSystem.AddComponent<MenuWeaponWheelController2D>();

			_weaponWheelMenuController.Initialize(
				_bootstrap,
				_inputDevice,
				_localizationManager,
				_bootstrapSubProcessMenuSystem.MenuManager,
				_bootstrapSubProcessPlayerSystems.PlayerBehaviour,
				_bootstrapSubProcessInteractionSystem.InteractionController,
				PlayerResourcesAmmoManager,
				WeaponController,
				_bootstrapSubProcessMenuSystem.CanvasMenuWeaponWheel,
				_bootstrapSubProcessMenuSystem.ViewModelWeaponWheel,
				_bootstrap.GameObjectPlayerCamera
			);
		}
		if ((weaponWheelMenuTypes == MenuWeaponWheelTypes._3D) && !(_weaponWheelMenuController is MenuWeaponWheelController3D))
		{
			if (_weaponWheelMenuController != null)
			{
				Object.Destroy(_weaponWheelMenuController as Component);
			}

			_weaponWheelMenuController = _GameObjectBootstrapWeaponSystem.AddComponent<MenuWeaponWheelController3D>();

			_weaponWheelMenuController.Initialize(
				_bootstrap,
				_inputDevice,
				_localizationManager,
				_bootstrapSubProcessMenuSystem.MenuManager,
				_bootstrapSubProcessPlayerSystems.PlayerBehaviour,
				_bootstrapSubProcessInteractionSystem.InteractionController,
				PlayerResourcesAmmoManager,
				WeaponController,
				_bootstrapSubProcessMenuSystem.CanvasMenuWeaponWheel,
				_bootstrapSubProcessMenuSystem.ViewModelWeaponWheel,
				_bootstrap.GameObjectPlayerCamera
			);
		}
	}
}