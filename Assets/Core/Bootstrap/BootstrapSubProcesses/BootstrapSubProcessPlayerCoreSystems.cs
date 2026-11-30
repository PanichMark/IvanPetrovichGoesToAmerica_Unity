using System.Collections;
using UnityEngine;

public class BootstrapSubProcessPlayerSystems
{
	private Bootstrap _bootstrap;
	private BootstrapSubProcessMenuSystem _bootstrapSubProcessMenuSystem;

	private GameController _gameController;
	private IInputDevice _inputDevice;
	private GameScenesManager _gameSceneManager;

	private GameObject _gameObjectPlayer;
	//private GameObject _gameObjectPlayerCollider;
	private GameObject _canvasMenuBackground;

	private GameObject _gameObjectPlayerHead;
	public GameObject GameObjectPlayerThirdPersonHandRight { get; private set; }
	public GameObject GameObjectPlayerThirdPersonHandLeft { get; private set; }
	public GameObject GameObjectPlayerFirstPersonHandRight { get; private set; }
	public GameObject GameObjectPlayerFirstPersonHandLeft { get; private set; }

	public TransferSkinnedMeshRendererArmatureBones TransferBonesFirstPerson { get; private set; }
	public TransferSkinnedMeshRendererArmatureBones TransferBonesThirdPerson {  get; private set; }	

	public AudioSource PlayerAudioVoice { get; private set; }
	public AudioSource PlayerAudioMovement { get; private set; }
	public AudioSource PlayerAudioWeaponRight { get; private set; }
	public AudioSource PlayerAudioWeaponLeft { get; private set; }

	public GameObject GameObjectPlayerHatSlot { get; private set; }

	private GameObject _gameObjectPlayerCamera;
	public GameObject PlayerCameraFirstPerson { get; private set; }
	public GameObject PlayerCameraPostProcessing {  get; private set; }
	private GameObject _gameobjectPlayerEyesLookAt;
	public PlayerBehaviourController PlayerBehaviour { get; private set; }
	public PlayerMovementController PlayerMovementController { get; private set; }
	public PlayerMovementStateMachineController PlayerMovementStateMachineController { get; private set; }
	private PlayerColliderController _playerColliderController;
	
	public PlayerCameraController PlayerCameraController { get; private set; }
	public PlayerCameraStateMachineController PlayerCameraStateMachineController { get; private set; }
	private PlayerCameraVolumeController _playerCameraBlurFilter;
	private PlayerCameraFirstPersonRenderer _playerCameraFirstPersonRender;

	private PlayerMovementAnimationController _playerMovementAnimationController;

	public PlayerHealthController PlayerResourcesHealthManager {  get; private set; }

	public PlayerManaController PlayerResourcesManaManager { get; private set; }

	public PlayerMoneyController PlayerResourcesMoneyManager { get; private set; }

	public BootstrapSubProcessPlayerSystems(
		Bootstrap bootstrap,
		BootstrapSubProcessScenesSystem bootstrapSubProcessSceneSystem,
		BootstrapSubProcessMenuSystem bootstrapSubProcessMenuSystem,
		GameController gameController,
		IInputDevice inputDevice,
		GameObject canvasMenuBackground,
		GameObject playerGameObject,
		GameObject playerMainCameraGameObject)
	{
		_bootstrap = bootstrap;
		_bootstrapSubProcessMenuSystem = bootstrapSubProcessMenuSystem;
		_gameController = gameController;
		_inputDevice = inputDevice;
		_gameSceneManager = bootstrapSubProcessSceneSystem.GameSceneManager;
		_canvasMenuBackground = canvasMenuBackground;
		_gameObjectPlayer = playerGameObject;
		_gameObjectPlayerCamera = playerMainCameraGameObject;
	}

	public IEnumerator Initialize()
	{
		//_gameObjectPlayerCollider = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "PlayerCollider");
		PlayerCameraFirstPerson = _bootstrap.FindDeepGameObject(_gameObjectPlayerCamera, "CameraFirstPerson");
		PlayerCameraPostProcessing = _bootstrap.FindDeepGameObject(_gameObjectPlayerCamera, "CameraIgnorePostProcessing");

		PlayerBehaviour = _gameObjectPlayer.GetComponent<PlayerBehaviourController>();
		PlayerMovementController = _gameObjectPlayer.GetComponent<PlayerMovementController>();
		PlayerMovementStateMachineController = _gameObjectPlayer.GetComponent<PlayerMovementStateMachineController>();
		_playerColliderController = _gameObjectPlayer.GetComponent<PlayerColliderController>();
		_playerMovementAnimationController = _gameObjectPlayer.GetComponent<PlayerMovementAnimationController>();

		PlayerCameraController = _gameObjectPlayerCamera.GetComponent<PlayerCameraController>();
		PlayerCameraStateMachineController = _gameObjectPlayerCamera.GetComponent<PlayerCameraStateMachineController>();
		_playerCameraBlurFilter = _gameObjectPlayerCamera.GetComponent<PlayerCameraVolumeController>();
		_playerCameraFirstPersonRender = _gameObjectPlayerCamera.GetComponent<PlayerCameraFirstPersonRenderer>();

		PlayerResourcesHealthManager = _gameObjectPlayer.GetComponent<PlayerHealthController>();
		PlayerResourcesManaManager = _gameObjectPlayer.GetComponent<PlayerManaController>();
		PlayerResourcesMoneyManager = _gameObjectPlayer.GetComponent<PlayerMoneyController>();

		_gameObjectPlayerHead = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "PlayerHead");
		_gameobjectPlayerEyesLookAt = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "EyesLookAt");
		GameObjectPlayerHatSlot = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "PlayerHatSlot");

		GameObjectPlayerFirstPersonHandRight = _bootstrap.FindDeepGameObject(_gameObjectPlayerCamera, "PlayerFirstPersonArmRight");
		GameObjectPlayerFirstPersonHandLeft = _bootstrap.FindDeepGameObject(_gameObjectPlayerCamera, "PlayerFirstPersonArmLeft");
		GameObjectPlayerThirdPersonHandRight = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "PlayerThirdPersonArmRight");
		GameObjectPlayerThirdPersonHandLeft = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "PlayerThirdPersonArmLeft");

		PlayerAudioVoice = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "PlayerAudioVoice").GetComponent<AudioSource>();
		PlayerAudioMovement = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "PlayerAudioMovement").GetComponent<AudioSource>();
		PlayerAudioWeaponRight = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "PlayerAudioWeaponRight").GetComponent<AudioSource>();
		PlayerAudioWeaponLeft = _bootstrap.FindDeepGameObject(_gameObjectPlayer, "PlayerAudioWeaponLeft").GetComponent<AudioSource>();

		TransferBonesThirdPerson = _gameObjectPlayer.GetComponent<TransferSkinnedMeshRendererArmatureBones>();
		TransferBonesFirstPerson = _gameObjectPlayerCamera.GetComponent<TransferSkinnedMeshRendererArmatureBones>();

		var canvasComponentBackgroundMenu = _canvasMenuBackground.GetComponent<Canvas>();
		var PlayerCameraComponentPostProcessing = PlayerCameraPostProcessing.GetComponent<Camera>();
		canvasComponentBackgroundMenu.worldCamera = PlayerCameraComponentPostProcessing;
		canvasComponentBackgroundMenu.planeDistance = 2;

		PlayerBehaviour.Initialize(
			_bootstrap,
			_inputDevice,
			_gameSceneManager);

		PlayerMovementController.Initialize(
			_bootstrap,
			_gameSceneManager,
			_bootstrapSubProcessMenuSystem.MenuManager,
			PlayerBehaviour);

		PlayerMovementStateMachineController.Initialize(
			_bootstrap,
			_inputDevice,
			_gameSceneManager,
			PlayerMovementController);

		_playerColliderController.Initialize(
			_bootstrap,
			PlayerMovementStateMachineController);

		PlayerCameraController.Initialize(
			_bootstrap,
			_gameController,
			_inputDevice,
			_gameSceneManager,
			_bootstrapSubProcessMenuSystem.MenuManager,
			_bootstrapSubProcessMenuSystem.PauseSubMenuSettingsSectionGeneralController,
			_bootstrapSubProcessMenuSystem.PauseSubMenuSettingsSectionControlsController,
			PlayerMovementController,
			_playerColliderController,
			_gameObjectPlayer,
			_gameObjectPlayerCamera);

		PlayerCameraStateMachineController.Initialize(
			_bootstrap,
			_inputDevice,
			_gameSceneManager,
			//_bootstrapSubProcessMenuSystem.PauseMenuConfirmActionController,
			PlayerMovementController,
			PlayerMovementStateMachineController,
			PlayerCameraController);

		_playerCameraBlurFilter.Initialize(
			_bootstrapSubProcessMenuSystem.MenuManager,
			_bootstrapSubProcessMenuSystem.PauseSubMenuSettingsSectionGeneralController,
			PlayerCameraFirstPerson);

		_playerCameraFirstPersonRender.Initialize(
			PlayerCameraStateMachineController,
			_gameObjectPlayerHead,
			GameObjectPlayerHatSlot);

		_playerMovementAnimationController.Initialize(
			_gameController,
			_inputDevice,
			PlayerBehaviour,
			PlayerMovementController,
			PlayerMovementStateMachineController,
			PlayerCameraStateMachineController,
			_gameObjectPlayer);

		PlayerResourcesHealthManager.Initialize(
			_bootstrap,
			_gameController,
			_playerMovementAnimationController,
			PlayerMovementStateMachineController,
			_bootstrapSubProcessMenuSystem.ViewModelHUDhealthAndMana,
			_bootstrapSubProcessMenuSystem.ViewModelWeaponWheel,
			_bootstrapSubProcessMenuSystem.JournalMenuSectionInventoryController);

		PlayerResourcesManaManager.Initialize(
			_bootstrapSubProcessMenuSystem.ViewModelHUDhealthAndMana,
			_bootstrapSubProcessMenuSystem.ViewModelWeaponWheel,
			_bootstrapSubProcessMenuSystem.JournalMenuSectionInventoryController);

		PlayerResourcesMoneyManager.Initialize(
			_bootstrapSubProcessMenuSystem.JournalMenuSectionInventoryController);

	ServiceLocator.Register<PlayerBehaviourController>(PlayerBehaviour);
ServiceLocator.Register<PlayerMovementController>(PlayerMovementController);
ServiceLocator.Register<PlayerMovementStateMachineController>(PlayerMovementStateMachineController);
ServiceLocator.Register<PlayerCameraController>(PlayerCameraController);
ServiceLocator.Register<PlayerCameraStateMachineController>(PlayerCameraStateMachineController);
ServiceLocator.Register<PlayerCameraVolumeController>(_playerCameraBlurFilter);

ServiceLocator.Register<PlayerHealthController>(PlayerResourcesHealthManager);
ServiceLocator.Register<PlayerManaController>(PlayerResourcesManaManager);
ServiceLocator.Register<PlayerMoneyController>(PlayerResourcesMoneyManager);

		ServiceLocator.Register(ServiceLocatorAudioSourcesEnum.PlayerAudioVoice, PlayerAudioVoice);
ServiceLocator.Register(ServiceLocatorAudioSourcesEnum.PlayerAudioMovement, PlayerAudioMovement);
ServiceLocator.Register(ServiceLocatorAudioSourcesEnum.PlayerAudioWeaponRight, PlayerAudioWeaponRight);
ServiceLocator.Register(ServiceLocatorAudioSourcesEnum.PlayerAudioWeaponLeft, PlayerAudioWeaponLeft);

	ServiceLocator.Register(ServiceLocatorPlayerGameObjectsEnum.Player, _gameObjectPlayer);
	ServiceLocator.Register(ServiceLocatorPlayerGameObjectsEnum.PlayerEyes, _gameobjectPlayerEyesLookAt);
	ServiceLocator.Register(ServiceLocatorPlayerGameObjectsEnum.PlayerHead, _gameObjectPlayerHead);
	//ServiceLocator.Register(ServiceLocatorPlayerGameObjectsEnum.PlayerCollider, _gameObjectPlayerCollider);
	ServiceLocator.Register(ServiceLocatorPlayerGameObjectsEnum.PlayerCamera, _gameObjectPlayerCamera);

		yield break;
	}
}