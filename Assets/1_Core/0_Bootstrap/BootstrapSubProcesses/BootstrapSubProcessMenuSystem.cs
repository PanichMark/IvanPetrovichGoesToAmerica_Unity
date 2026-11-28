using System.Collections;
using UnityEngine;

public class BootstrapSubProcessMenuSystem
{
	private Bootstrap _bootstrap;

	private BootstrapSubProcessScenesSystem _bootstrapSubProcessSceneSystem;
	private GameObject _canvasHUDmission;
	private BootstrapSubProcessSaveLoadSystem _bootstrapSubProcessSaveLoadSystem;
	private MenuBackgroundController _menuBackgroundController;
	private GameTutorialsList _tutorialsList;
	private GameObject _canvasMainMenuChooseMission;
	private GameObject _canvasBootstrapSignTermsAndConditions;
	private GameObject _canvasJournalMenu;
	public MenuJournalController JournalMenuController { get; private set; }
	private ViewModelMenuJournal _viewModelJournalMenu;
	private GameplayCanvases _gameplayCanvases;

	public ViewModelMenuJournalSectionInventory ViewModelJournalMenuSectionInventory { get; private set; }
	private ViewModelMenuJournalSectionMissionInfo _viewModelJournalMenuSectionMissionInfo;
	//private ViewModelJournalMenuSectionStatistics _viewModelJournalMenuSectionStatistics;
	//private ViewModelJournalMenuSectionSkillTree _viewModelJournalMenuSectionSkillTree;
	public MenuJournalSectionMissionInfoController JournalMenuSectionMissionInfoController { get; private set; }
	public MenuJournalSectionInventoryController JournalMenuSectionInventoryController { get; private set; }
	public ViewModelBootstrapSignTermsAndConditions ViewModelBootstrapSignTermsAndConditions { get; private set; }
	public ViewModelHUDsavingProcess ViewModelSavingProcess { get; private set; }
	public ViewModelMenuMainChooseMission ViewModelMainMenuChooseMission { get; private set; }
	private HUDsavingProcessController _savingProcessController;
	public ViewModelMenuPause ViewModelPauseMenu {  get; private set; }
	private ViewModelMenuPauseSubmenuSave _viewModelPauseSubMenuSave;
	private ViewModelMenuPauseSubmenuLoad _viewModelPauseSubMenuLoad;
	private ViewModelMenuPauseSubmenuAppearance _viewModelPauseSubMenuAppearance;
	private ViewModelMenuPauseSubmenuTutorial _viewModelPauseSubMenuTutorial;
	private ViewModelMenuPauseSubmenuSettings _viewModelPauseSubMenuSettings;
	private ViewModelMenuConfirmAction _viewModelPauseMenuConfirmAction;
	private ViewModelMenuMainReadNews _viewModelMainMenuReadNews;
	private GameObject _canvasSavingProcess;
	public HUDmissionsController HUDmissionsController { get; private set; }
	private GameObject _canvasMenuChooseFirstLanguage;
	public ViewModelHUDmission ViewModelHUDMission { get; private set; }
	public ViewModelMenuWeaponWheel ViewModelWeaponWheel { get; private set; }
	public ViewModelHUDhealthAndMana ViewModelHUDhealthAndMana {  get; private set; }
	public ViewModelHUDweapons ViewModelHUDAmmo {  get; private set; }
	public ViewModelHUDinteraction ViewModelHUDInteraction { get; private set; }
	public ViewModelMenuNote ViewModelMenuNote { get; private set; }
	public ViewModelMenuLockMechanical ViewModelMenuLockpickMechanical { get; private set; }
	public ViewModelMenuLockElectronic ViewModelMenuLockpickElectronic { get; private set; }
	public ViewModelMenuDialogue ViewModelMenuDialogue { get; private set; }

	public ViewModelMenuCutscene ViewModelMenuCutscene { get; private set; }
	public ViewModelBootstrapChooseFirstLanguage ViewModelMenuChooseFirstLanguage { get; private set; }

	private ViewModelMenuPauseSubmenuSettingsSectionGeneral _viewModelPauseSubMenuSettingsSectionGeneral;
	private ViewModelMenuPauseSubmenuSettingsGameDifficultyController _viewModelPauseSubMenuSettingsGameDifficultyController;
	private ViewModelMenuPauseSubmenuSettingsSectionControls _viewModelPauseSubMenuSettingsSectionControls;
	private ViewModelMenuPauseSubmenuSettingsSectionGraphics _viewModelPauseSubMenuSettingsSectionGraphics;
	public ViewModelMenuPauseSubmenuSettingsSectionAudio ViewModelPauseSubMenuSettingsSectionAudio { get; private set; }
	
	private GameController _gameController;
	private IInputDevice _inputDevice;
	private LocalizationManager _localizationManager;

	private GameScenesManager _gameSceneManager;
	private JsonSaveLoadController _saveLoadController;

	private GameObject _gameObjectBootstrapMenuSystem;
	public MenuManager MenuManager { get; private set; }

	public MenuPauseController PauseMenuController { get; private set; }
	public GameObject CanvasHUDinteraction {  get; private set; }
	private GameObject _canvasMenuNote;
	private GameObject _canvasMenuLockpickMechanical;
	private GameObject _canvasMenuLockpickElectronic;
	private GameObject _canvasMenuDialogue;


	private GameObject _canvasMenuBackground;
	private GameObject _canvasPauseMenu;

	private MenuPauseSubmenuSaveController _pauseSubMenuSaveController;
	private GameObject _canvasPauseSubMenuSave;


	private MenuPauseSubmenuLoadController _pauseSubMenuLoadController;
	private GameObject _canvasPauseSubMenuLoad;


	private MenuPauseSubmenuAppearanceController _pauseSubMenuAppearanceController;
	private GameObject _canvasPauseSubMenuAppearance;

	private GameObject _canvasHUDmonocular;
	private MenuPauseSubmenuTutorialController _pauseSubMenuTutorialController;
	private GameObject _canvasPauseSubMenuTutorial;


	public MenuPauseSubmenuSettingsController PauseSubMenuSettingsController { get; private set; }
	private GameObject _canvasPauseSubMenuSettings;

	public MenuPauseSubmenuSettingsSectionGeneralController PauseSubMenuSettingsSectionGeneralController { get; private set; }


	public MenuPauseSubmenuSettingsSectionControlsController PauseSubMenuSettingsSectionControlsController {  get; private set; }

	private MenuPauseSubmenuSettingsGameDifficultyController _pauseSubMenuSettingsGameDifficultyController;
	private GameObject _canvasPauseSubMenuSettingsGameDifficultyController;


	public MenuPauseSubmenuSettingsSectionGraphicsController PauseSubMenuSettingsSectionGraphicsController { get; private set; }


	public MenuPauseSubmenuSettingsSectionAudioController PauseSubMenuSettingsSectionAudioController { get; private set; }


	

	public MenuConfirmActionController PauseMenuConfirmActionController {  get; private set; }
	private GameObject _canvasMenuConfirmAction;
	

	private GameObject _canvasMainMenuReadNews;

	private GameObject _canvasMenuCutscene;

	public HUDhealthAndManaController HUDhealthAndManaController { get; private set; }
	private GameObject _canvasHUDhealthAndMana;

	public PlayerWeaponAmmoController PlayerResourcesAmmoManager { get; private set; }
	public HUDweaponsController HUDammoController { get; private set; }

	public GameObject CanvasHUDammo {  get; private set; }

	public GameObject CanvasMenuWeaponWheel {  get; private set; }


	public BootstrapSubProcessMenuSystem(
		Bootstrap bootstrap,
		BootstrapSubProcessScenesSystem bootstrapSubProcessSceneSystem,
		BootstrapSubProcessSaveLoadSystem bootstrapSubProcessSaveLoadSystem,
		GameController gameController,
		IInputDevice inputDevice,
		LocalizationManager localizationManager,
		GameObject canvasMenuChooseFirstLanguage,
		GameObject canvasMenuBackground,
		GameObject canvasSavingProcess,
		GameObject canvasPauseMenu,
		GameObject canvasPauseSubMenuSave,
		GameObject canvasPauseSubMenuLoad,
		GameObject canvasPauseSubMenuAppearance,
		GameObject canvasPauseSubMenuTutorial,
		GameObject canvasPauseSubMenuSettings,
		GameObject canvasPauseSubMenuSettingsGameDifficultyController,
		GameObject canvasMenuConfirmAction,
		GameObject canvasMainMenuReadNews,
		GameObject canvasJournalMenu,
		GameObject canvasMenuWeaponWheel,
		GameObject canvasMenuCutscene,
		GameObject canvasHUDhealthAndMana,
		GameObject canvasHUDammo,
		GameObject canvasHUDinteraction,
		GameObject canvasHUDmission,
		GameObject canvasMenuNote,
		GameObject canvasMenuLockpickMechanical,
		GameObject canvasMenuLockpickElectronic,
		GameObject canvasMenuDialogue,
		GameObject canvasMainMenuChooseMission,
		GameObject canvasBootstrapSignTermsAndConditions,
		GameObject canvasHUDmonocular)
	{
		_canvasJournalMenu = canvasJournalMenu;
		_canvasHUDmonocular = canvasHUDmonocular;
		_canvasSavingProcess = canvasSavingProcess;
		_bootstrapSubProcessSaveLoadSystem = bootstrapSubProcessSaveLoadSystem;
		_canvasBootstrapSignTermsAndConditions = canvasBootstrapSignTermsAndConditions;
		_bootstrap = bootstrap;
		_bootstrapSubProcessSceneSystem = bootstrapSubProcessSceneSystem;
		_gameController = gameController;
		_inputDevice = inputDevice;
		_localizationManager = localizationManager;
		_gameSceneManager = bootstrapSubProcessSceneSystem.GameSceneManager;
		_saveLoadController = bootstrapSubProcessSaveLoadSystem.SaveLoadController;
		_canvasMenuChooseFirstLanguage = canvasMenuChooseFirstLanguage;
		_canvasMenuBackground = canvasMenuBackground;
		_canvasPauseMenu = canvasPauseMenu;
		_canvasPauseSubMenuSave = canvasPauseSubMenuSave;
		_canvasPauseSubMenuLoad = canvasPauseSubMenuLoad;
		_canvasPauseSubMenuAppearance = canvasPauseSubMenuAppearance;
		_canvasPauseSubMenuTutorial = canvasPauseSubMenuTutorial;
		_canvasPauseSubMenuSettings = canvasPauseSubMenuSettings;
		_canvasPauseSubMenuSettingsGameDifficultyController = canvasPauseSubMenuSettingsGameDifficultyController;
		_canvasMenuConfirmAction = canvasMenuConfirmAction;
		_canvasMainMenuReadNews = canvasMainMenuReadNews;
		_canvasMenuCutscene = canvasMenuCutscene;
		CanvasMenuWeaponWheel = canvasMenuWeaponWheel;
		_canvasHUDhealthAndMana = canvasHUDhealthAndMana;
		CanvasHUDammo = canvasHUDammo;
		_canvasHUDmission = canvasHUDmission;
		CanvasHUDinteraction = canvasHUDinteraction;
		_canvasMenuLockpickMechanical = canvasMenuLockpickMechanical;
		_canvasMenuLockpickElectronic = canvasMenuLockpickElectronic;
		_canvasMenuDialogue = canvasMenuDialogue;
		_canvasMenuNote = canvasMenuNote;
		_canvasMainMenuChooseMission = canvasMainMenuChooseMission;

		_tutorialsList = bootstrap.GameData.GameTutorialsList;
	}

	public IEnumerator Initialize()
	{
		_gameObjectBootstrapMenuSystem = new GameObject("Bootstrap_MenuSystem");

		MenuManager = _gameObjectBootstrapMenuSystem.AddComponent<MenuManager>();
		_menuBackgroundController = _gameObjectBootstrapMenuSystem.AddComponent<MenuBackgroundController>();
		PauseMenuController = _gameObjectBootstrapMenuSystem.AddComponent<MenuPauseController>();
		_pauseSubMenuSaveController = _gameObjectBootstrapMenuSystem.AddComponent<MenuPauseSubmenuSaveController>();
		_pauseSubMenuLoadController = _gameObjectBootstrapMenuSystem.AddComponent<MenuPauseSubmenuLoadController>();
		_pauseSubMenuTutorialController = _gameObjectBootstrapMenuSystem.AddComponent<MenuPauseSubmenuTutorialController>();
		//_pauseSubMenuAppearanceController = _gameObjectBootstrapMenuSystem.AddComponent<PauseSubMenuAppearanceController>();
		PauseSubMenuSettingsController = _gameObjectBootstrapMenuSystem.AddComponent<MenuPauseSubmenuSettingsController>();
		PauseSubMenuSettingsSectionGeneralController = _gameObjectBootstrapMenuSystem.AddComponent<MenuPauseSubmenuSettingsSectionGeneralController>();
		_pauseSubMenuSettingsGameDifficultyController = _gameObjectBootstrapMenuSystem.AddComponent<MenuPauseSubmenuSettingsGameDifficultyController>();
		PauseSubMenuSettingsSectionControlsController = _gameObjectBootstrapMenuSystem.AddComponent<MenuPauseSubmenuSettingsSectionControlsController>();
		PauseSubMenuSettingsSectionGraphicsController = _gameObjectBootstrapMenuSystem.AddComponent<MenuPauseSubmenuSettingsSectionGraphicsController>();
		PauseSubMenuSettingsSectionAudioController = _gameObjectBootstrapMenuSystem.AddComponent<MenuPauseSubmenuSettingsSectionAudioController>();
		PauseMenuConfirmActionController = _gameObjectBootstrapMenuSystem.AddComponent<MenuConfirmActionController>();
		HUDhealthAndManaController = _gameObjectBootstrapMenuSystem.AddComponent<HUDhealthAndManaController>();
		HUDammoController = _gameObjectBootstrapMenuSystem.AddComponent<HUDweaponsController>();
		HUDmissionsController = _gameObjectBootstrapMenuSystem.AddComponent<HUDmissionsController>();
		_savingProcessController = _gameObjectBootstrapMenuSystem.AddComponent<HUDsavingProcessController>();
		JournalMenuSectionMissionInfoController = _gameObjectBootstrapMenuSystem.AddComponent<MenuJournalSectionMissionInfoController>();
		JournalMenuController = _gameObjectBootstrapMenuSystem.AddComponent<MenuJournalController>();
		JournalMenuSectionInventoryController = _gameObjectBootstrapMenuSystem.AddComponent<MenuJournalSectionInventoryController>();
		// В методе Initialize() класса BootstrapSubProcessMenuSystem (после инициализации всех ViewModel)
		_gameplayCanvases = new GameplayCanvases(
			_canvasMenuLockpickMechanical,
			_canvasMenuLockpickElectronic,
			_canvasMenuNote,
			_canvasMenuDialogue,
			_canvasMainMenuChooseMission,
			_canvasMainMenuReadNews,
			_canvasMenuCutscene,
			_canvasHUDmonocular);

		ViewModelMenuChooseFirstLanguage = new ViewModelBootstrapChooseFirstLanguage(_bootstrap, _canvasMenuChooseFirstLanguage);

		ViewModelPauseMenu = new ViewModelMenuPause(_bootstrap, _canvasPauseMenu);
		_viewModelPauseSubMenuSave = new ViewModelMenuPauseSubmenuSave(_bootstrap, _canvasPauseSubMenuSave);
		_viewModelPauseSubMenuLoad = new ViewModelMenuPauseSubmenuLoad(_bootstrap, _canvasPauseSubMenuLoad);
		//_viewModelPauseSubMenuAppearance = new ViewModelPauseSubMenuAppearance(_bootstrap, _canvasPauseSubMenuAppearance);
		_viewModelPauseSubMenuTutorial = new ViewModelMenuPauseSubmenuTutorial(_bootstrap, _canvasPauseSubMenuTutorial);
		_viewModelPauseSubMenuSettings = new ViewModelMenuPauseSubmenuSettings(_bootstrap, _canvasPauseSubMenuSettings);
		_viewModelPauseSubMenuSettingsGameDifficultyController = new ViewModelMenuPauseSubmenuSettingsGameDifficultyController(_bootstrap, _canvasPauseSubMenuSettingsGameDifficultyController);
		_viewModelPauseMenuConfirmAction = new ViewModelMenuConfirmAction(_bootstrap, _canvasMenuConfirmAction);
		_viewModelMainMenuReadNews = new ViewModelMenuMainReadNews(_bootstrap, _canvasMainMenuReadNews);
		ViewModelHUDhealthAndMana = new ViewModelHUDhealthAndMana(_bootstrap, _canvasHUDhealthAndMana);
		ViewModelHUDAmmo = new ViewModelHUDweapons(_bootstrap, CanvasHUDammo);
		ViewModelWeaponWheel = new ViewModelMenuWeaponWheel(_bootstrap, CanvasMenuWeaponWheel);
		ViewModelHUDMission = new ViewModelHUDmission(_bootstrap, _canvasHUDmission);
		ViewModelSavingProcess = new ViewModelHUDsavingProcess(_bootstrap, _canvasSavingProcess);
		ViewModelHUDInteraction = new ViewModelHUDinteraction(_bootstrap, CanvasHUDinteraction);
		ViewModelMenuNote = new ViewModelMenuNote(_bootstrap, _canvasMenuNote);
		ViewModelMenuLockpickMechanical = new ViewModelMenuLockMechanical(_bootstrap, _canvasMenuLockpickMechanical);
		ViewModelMenuLockpickElectronic = new ViewModelMenuLockElectronic(_bootstrap, _canvasMenuLockpickElectronic);
		ViewModelMenuDialogue = new ViewModelMenuDialogue(_bootstrap, _canvasMenuDialogue);
		ViewModelMenuCutscene = new ViewModelMenuCutscene(_bootstrap, _canvasMenuCutscene);
		ViewModelBootstrapSignTermsAndConditions = new ViewModelBootstrapSignTermsAndConditions(_bootstrap, _canvasBootstrapSignTermsAndConditions);
		ViewModelMainMenuChooseMission = new ViewModelMenuMainChooseMission(_bootstrap, _canvasMainMenuChooseMission);

		_viewModelPauseSubMenuSettingsSectionGeneral = new ViewModelMenuPauseSubmenuSettingsSectionGeneral(_bootstrap, _canvasPauseSubMenuSettings);
		_viewModelPauseSubMenuSettingsSectionControls = new ViewModelMenuPauseSubmenuSettingsSectionControls(_bootstrap, _canvasPauseSubMenuSettings);
		_viewModelPauseSubMenuSettingsSectionGraphics = new ViewModelMenuPauseSubmenuSettingsSectionGraphics(_bootstrap, _canvasPauseSubMenuSettings);
		ViewModelPauseSubMenuSettingsSectionAudio = new ViewModelMenuPauseSubmenuSettingsSectionAudio(_bootstrap, _canvasPauseSubMenuSettings);

		_viewModelJournalMenu = new ViewModelMenuJournal(_bootstrap, _canvasJournalMenu);
		ViewModelJournalMenuSectionInventory  = new ViewModelMenuJournalSectionInventory(_bootstrap, _canvasJournalMenu);
		_viewModelJournalMenuSectionMissionInfo = new ViewModelMenuJournalSectionMissionInfo(_bootstrap, _canvasJournalMenu);
		//_viewModelJournalMenuSectionStatistics = new ViewModelJournalMenuSectionStatistics(_bootstrap, _canvasJournalMenu);


		MenuManager.Initialize(
			_bootstrap,
			_gameController,
			_inputDevice,
			_gameSceneManager);

		_menuBackgroundController.Initialize(
			MenuManager,
			_canvasMenuBackground);

		PauseMenuController.Initialize(
			_bootstrap,
			_gameController,
			_inputDevice,
			_localizationManager,
			_gameSceneManager,
			MenuManager,
			_menuBackgroundController,
			_canvasPauseMenu,
			ViewModelPauseMenu);

		_pauseSubMenuSaveController.Initialize(
			_bootstrap,
			_localizationManager,
			_saveLoadController,
			PauseMenuController,
			_bootstrap.GameData.GameScenesList,
			_canvasPauseSubMenuSave,
			_viewModelPauseSubMenuSave);

		_pauseSubMenuLoadController.Initialize(
			_bootstrap,
			_localizationManager,
			_saveLoadController,
			PauseMenuController,
			_bootstrap.GameData.GameScenesList,
			_canvasPauseSubMenuLoad,
			_viewModelPauseSubMenuLoad);

		/*
		_pauseSubMenuAppearanceController.Initialize(
			PauseMenuController,
			_canvasPauseSubMenuAppearance,
			_viewModelPauseSubMenuAppearance);
		*/

		_pauseSubMenuTutorialController.Initialize(
			_inputDevice,
			_localizationManager,
			PauseMenuController,
			_canvasPauseSubMenuTutorial,
			_tutorialsList,
			_viewModelPauseSubMenuTutorial);

		PauseSubMenuSettingsController.Initialize(
			_localizationManager,
			PauseMenuController,
			_canvasPauseSubMenuSettings,
			_viewModelPauseSubMenuSettings);

		PauseSubMenuSettingsSectionGeneralController.Initialize(
			_bootstrap,
			_gameController,
			_inputDevice,	
			_localizationManager,
			_bootstrapSubProcessSaveLoadSystem.PauseSubMenuSettingsPlayerPrefs,
			MenuManager,
			PauseMenuController,
			PauseSubMenuSettingsController,
			_viewModelPauseSubMenuSettingsSectionGeneral);

		_pauseSubMenuSettingsGameDifficultyController.Initialize(
			_localizationManager,
			PauseSubMenuSettingsSectionGeneralController,
			_bootstrap.GameData.GameDifficultiesList,
			_canvasPauseSubMenuSettingsGameDifficultyController,
			_viewModelPauseSubMenuSettingsGameDifficultyController);

		PauseSubMenuSettingsSectionControlsController.Initialize(
			_inputDevice,
			_localizationManager,
			_bootstrapSubProcessSaveLoadSystem.PauseSubMenuSettingsPlayerPrefs,
			PauseMenuController,
			_viewModelPauseSubMenuSettingsSectionControls);

		PauseSubMenuSettingsSectionGraphicsController.Initialize(
			_bootstrap,
			_localizationManager,
			_bootstrapSubProcessSaveLoadSystem.PauseSubMenuSettingsPlayerPrefs,
			_gameSceneManager,
			_viewModelPauseSubMenuSettingsSectionGraphics);

		PauseSubMenuSettingsSectionAudioController.Initialize(
			_bootstrap,
			_localizationManager,
			_bootstrapSubProcessSaveLoadSystem.PauseSubMenuSettingsPlayerPrefs,
			PauseMenuController,
			ViewModelPauseSubMenuSettingsSectionAudio,
			_bootstrap.GameData.AudioMixer);

		PauseMenuConfirmActionController.Initialize(
			_gameController,
			_localizationManager,
			_gameSceneManager,
			_saveLoadController,
			MenuManager,
			PauseMenuController,
			_pauseSubMenuSaveController,
			_pauseSubMenuLoadController,
			PauseSubMenuSettingsController,
			PauseSubMenuSettingsSectionGeneralController,
			PauseSubMenuSettingsSectionControlsController,
			PauseSubMenuSettingsSectionGraphicsController,
			PauseSubMenuSettingsSectionAudioController,
			_canvasMenuConfirmAction,
			_viewModelPauseMenuConfirmAction);

		HUDhealthAndManaController.Initialize(
			_gameController,
			_bootstrapSubProcessSceneSystem.GameSceneManager,
			MenuManager,
			PauseSubMenuSettingsSectionGeneralController,
			_canvasHUDhealthAndMana,
			ViewModelHUDhealthAndMana);

		HUDmissionsController.Initialize(
			_gameController,
			_localizationManager,
			_gameSceneManager,
			MenuManager,
			PauseSubMenuSettingsSectionGeneralController,
			_canvasHUDmission,
			ViewModelHUDMission);

		_savingProcessController.Initialize(
			_saveLoadController,
			_canvasSavingProcess,
			ViewModelSavingProcess);

		JournalMenuController.Initialize(
			_localizationManager,
			MenuManager,
			_canvasJournalMenu,
			_viewModelJournalMenu);

		JournalMenuSectionMissionInfoController.Initialize(
			_bootstrap,
			_localizationManager,
			_gameSceneManager,
			//_journalMenuController,
			_viewModelJournalMenuSectionMissionInfo);

		JournalMenuSectionInventoryController.Initialize(
			_bootstrap,
			_localizationManager,
			ViewModelJournalMenuSectionInventory);

		ServiceLocator.Register<MenuPauseSubmenuSettingsGameDifficultyController>(_pauseSubMenuSettingsGameDifficultyController);
		ServiceLocator.Register<MenuConfirmActionController>(PauseMenuConfirmActionController);
		ServiceLocator.Register<MenuManager>(MenuManager);
		ServiceLocator.Register<MenuPauseController>(PauseMenuController);
		ServiceLocator.Register<MenuPauseSubmenuSettingsController>(PauseSubMenuSettingsController);
		ServiceLocator.Register<MenuPauseSubmenuSettingsSectionGeneralController>(PauseSubMenuSettingsSectionGeneralController);
		ServiceLocator.Register<MenuBackgroundController>(_menuBackgroundController);

		ServiceLocator.Register<GameplayCanvases>(_gameplayCanvases);
		ServiceLocator.Register<HUDmissionsController>(HUDmissionsController);

		ServiceLocator.Register<ViewModelMenuDialogue>(ViewModelMenuDialogue);

		ServiceLocator.Register<ViewModelMenuMainChooseMission>(ViewModelMainMenuChooseMission);
		ServiceLocator.Register<ViewModelMenuMainReadNews>(_viewModelMainMenuReadNews);
		ServiceLocator.Register<ViewModelMenuCutscene>(ViewModelMenuCutscene);
		ServiceLocator.Register<ViewModelMenuNote>(ViewModelMenuNote);
		ServiceLocator.Register<ViewModelMenuLockMechanical>(ViewModelMenuLockpickMechanical);
		ServiceLocator.Register<ViewModelMenuLockElectronic>(ViewModelMenuLockpickElectronic);
		ServiceLocator.Register<ViewModelHUDweapons>(ViewModelHUDAmmo);
		ServiceLocator.Register<ViewModelHUDinteraction>(ViewModelHUDInteraction);

		yield break;
	}
}