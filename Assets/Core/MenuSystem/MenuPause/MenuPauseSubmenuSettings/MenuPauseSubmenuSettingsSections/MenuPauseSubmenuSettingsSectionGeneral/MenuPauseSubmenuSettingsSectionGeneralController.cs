using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuPauseSubmenuSettingsSectionGeneralController : MonoBehaviour
{
	private Bootstrap _bootstrap;
	private GameController _gameController;
	private IInputDevice _inputDevice;
	private LocalizationManager _localizationManager;
	private MenuManager _menuManager;
	private MenuPauseController _pausedMenuController;
	private MenuPauseSubmenuSettingsController _pauseSubMenuSettingsController;

	private GameObject _dropdownScreenResolution;
	private TMP_Dropdown _dropdownComponentScreenResolution;
	private GameObject _textDropdownScreenResolution;
	private TextMeshProUGUI _textComponentDropdownScreenResolution;

	private GameObject _dropdownWindowType;
	private TMP_Dropdown _dropdownComponentWindowType;
	private GameObject _textDropdownWindowType;
	private TextMeshProUGUI _textComponentDropdownWindowType;

	private GameObject _dropdownLimitFPS;
	private TMP_Dropdown _dropdownComponentLimitFPS;
	private GameObject _textDropdownLimitFPS;
	private TextMeshProUGUI _textComponentDropdownLimitFPS;
	private int _currentFPSlimit;

	private GameObject _dropdownHUDType;
	private TMP_Dropdown _dropdownComponentHUDType;
	private GameObject _textDropdownHUDType;
	private TextMeshProUGUI _textComponentDropdownHUDType;
	public delegate void HUDtypeHandler();
	public event HUDtypeHandler OnHUDfull;
	public event HUDtypeHandler OnHUDdialoguesOnly;
	public event HUDtypeHandler OnHUDdialoguesHide;
	public event HUDtypeHandler OnHUDturnOff;

	private GameObject _dropdownWeaponWheelType;
	private TMP_Dropdown _dropdownComponentWeaponWheelType;
	private GameObject _textDropdownWeaponWheelType;
	private TextMeshProUGUI _textComponentDropdownWeaponWheelType;
	private MenuWeaponWheelTypes _currentWeaponWheelMenuType;

	private GameObject _sliderCameraFOV;
	private Slider _sliderComponentCameraFOV;
	public float CurrentValueCameraFOV { get; private set; }
	private const float _MIN_VALUE_CAMERA_FOV = 60f;
	public float MIN_VALUE_CAMERA_FOV => _MIN_VALUE_CAMERA_FOV;
	private const float _MAX_VALUE_CAMERA_FOV = 120f;
	public float MAX_VALUE_CAMERA_FOV => _MAX_VALUE_CAMERA_FOV;
	private GameObject _textNumberSliderCameraFOV;
	private TextMeshProUGUI _textComponentNumberSliderCameraFOV;
	private GameObject _textSliderCameraFOV;
	private TextMeshProUGUI _textComponentSliderCameraFOV;
	public delegate void CameraFOVeventHandler(float newCameraFOV, float MIN_VALUE_CAMERA_FOV, float MAX_VALUE_CAMERA_FOV);
	public event CameraFOVeventHandler OnCameraFOVchanged;

	private GameObject _sliderScreenBrightness;
	private Slider _sliderComponentScreenBrightness;
	private float _currentValueScreenBrightness;
	private const float _MIN_VALUE_SCREEN_BRIGHTNESS = 0f;
	private const float _MAX_VALUE_SCREEN_BRIGHTNESS = 100f;
	private const float _DEFAULT_VALUE_SCREEN_BRIGHTNESS = 50f;
	private GameObject _textNumberSliderScreenBrightness;
	private TextMeshProUGUI _textComponentNumberSliderScreenBrightness;
	private GameObject _textSliderScreenBrightness;
	private TextMeshProUGUI _textComponentSliderScreenBrightness;
	public delegate void ScreenBrightnessHandler(int brightnessValue);
	public event ScreenBrightnessHandler OnScreenBrightnessChanged;

	private GameObject _buttonGameDifficulty;
	private Button _buttonComponentGameDifficulty;
	private GameObject _textButtonGameDifficulty;
	private TextMeshProUGUI _textComponentButtonGameDifficulty;
	private GameObject _textButtonDifficultyNormal;
	private TextMeshProUGUI _textComponentButtonDifficultyNormal;
	public delegate void SubMenuChooseGameDifficultyHandler();
	public event SubMenuChooseGameDifficultyHandler OnOpenSubMenuGameDifficulty;
	public event SubMenuChooseGameDifficultyHandler OnCloseSubMenuGameDifficulty;

	private GameObject _toggleShowIngameHints;
	private Toggle _toggleComponentShowIngameHints;
	private GameObject _textToggleShowIngameHints;
	private TextMeshProUGUI _textComponentToggleShowIngameHints;
	public bool AreIngameTutorialsEnabled { get; private set; }

	private GameObject _toggleShowBlood;
	private Toggle _toggleComponentShowBlood;
	private GameObject _textToggleShowBlood;
	private TextMeshProUGUI _textComponentToggleShowBlood;
	private bool _isBloodEnabled;
	public delegate void BloodVisibilityHandler();
	public event BloodVisibilityHandler OnShowBlood;
	public event BloodVisibilityHandler OnHideBlood;

	public delegate void SavePlayerPrefsCameraSettingsEventHandler();
	public event SavePlayerPrefsCameraSettingsEventHandler OnSaveCameraSettingsData;

	private PlayerPrefsSettingsController _playerPrefsSettingsController;

	public void Initialize(
		Bootstrap bootstrap,
		GameController gameController,
		IInputDevice inputDevice,
		LocalizationManager localizationManager,
		PlayerPrefsSettingsController playerPrefsSettingsController,
		MenuManager menuManager,
		MenuPauseController pausedMenuController,
		MenuPauseSubmenuSettingsController pauseSubMenuSettingsController,
		ViewModelMenuPauseSubmenuSettingsSectionGeneral viewModelPauseSubMenuSettings)
	{
		_bootstrap = bootstrap;
		_gameController = gameController;
		_inputDevice = inputDevice;
		_localizationManager = localizationManager;
		_playerPrefsSettingsController = playerPrefsSettingsController;
		_menuManager = menuManager;
		_pausedMenuController = pausedMenuController;
		_pauseSubMenuSettingsController = pauseSubMenuSettingsController;
		_textComponentNumberSliderCameraFOV = viewModelPauseSubMenuSettings.NumberSliderCameraFOV.GetComponent<TextMeshProUGUI>();

		_dropdownScreenResolution = viewModelPauseSubMenuSettings.DropdownScreenResolution;
		_dropdownComponentScreenResolution = viewModelPauseSubMenuSettings.DropdownScreenResolution.GetComponent<TMP_Dropdown>();
		_dropdownComponentScreenResolution.onValueChanged.AddListener(SetScreenResolution);
		_textDropdownScreenResolution = viewModelPauseSubMenuSettings.TextDropdownScreenResolution;
		_textComponentDropdownScreenResolution = viewModelPauseSubMenuSettings.TextDropdownScreenResolution.GetComponent<TextMeshProUGUI>();

		_dropdownWindowType = viewModelPauseSubMenuSettings.DropdownWindowType;
		_dropdownComponentWindowType = viewModelPauseSubMenuSettings.DropdownWindowType.GetComponent<TMP_Dropdown>();
		_dropdownComponentWindowType.onValueChanged.AddListener(SetWindowType);
		_textDropdownWindowType = viewModelPauseSubMenuSettings.TextDropdownWindowType;
		_textComponentDropdownWindowType = viewModelPauseSubMenuSettings.TextDropdownWindowType.GetComponent<TextMeshProUGUI>();

		_dropdownLimitFPS = viewModelPauseSubMenuSettings.DropdownLimitFPS;
		_dropdownComponentLimitFPS = viewModelPauseSubMenuSettings.DropdownLimitFPS.GetComponent<TMP_Dropdown>();
		_dropdownComponentLimitFPS.onValueChanged.AddListener(SetFPSlimit);
		_textDropdownLimitFPS = viewModelPauseSubMenuSettings.TextDropdownLimitFPS;
		_textComponentDropdownLimitFPS = viewModelPauseSubMenuSettings.TextDropdownLimitFPS.GetComponent<TextMeshProUGUI>();

		_dropdownHUDType = viewModelPauseSubMenuSettings.DropdownHUDType;
		_dropdownComponentHUDType = viewModelPauseSubMenuSettings.DropdownHUDType.GetComponent<TMP_Dropdown>();
		_dropdownComponentHUDType.onValueChanged.AddListener(SetHUDType);
		_textDropdownHUDType = viewModelPauseSubMenuSettings.TextDropdownHUDType;
		_textComponentDropdownHUDType = viewModelPauseSubMenuSettings.TextDropdownHUDType.GetComponent<TextMeshProUGUI>();

		_dropdownWeaponWheelType = viewModelPauseSubMenuSettings.DropdownWeaponWheelType;
		_dropdownComponentWeaponWheelType = viewModelPauseSubMenuSettings.DropdownWeaponWheelType.GetComponent<TMP_Dropdown>();
		_dropdownComponentWeaponWheelType.onValueChanged.AddListener(SetWeaponWheelType);
		_textDropdownWeaponWheelType = viewModelPauseSubMenuSettings.TextDropdownWeaponWheelType;
		_textComponentDropdownWeaponWheelType = viewModelPauseSubMenuSettings.TextDropdownWeaponWheelType.GetComponent<TextMeshProUGUI>();

		_sliderCameraFOV = viewModelPauseSubMenuSettings.SliderCameraFOV;
		_sliderComponentCameraFOV = viewModelPauseSubMenuSettings.SliderCameraFOV.GetComponent<Slider>();
		_sliderComponentCameraFOV.minValue = _MIN_VALUE_CAMERA_FOV;
		_sliderComponentCameraFOV.maxValue = _MAX_VALUE_CAMERA_FOV;
		_sliderComponentCameraFOV.onValueChanged.AddListener(SetCameraFOV);
		_textNumberSliderCameraFOV = viewModelPauseSubMenuSettings.NumberSliderCameraFOV;
		_textComponentNumberSliderCameraFOV = viewModelPauseSubMenuSettings.NumberSliderCameraFOV.GetComponent<TextMeshProUGUI>();
		_textSliderCameraFOV = viewModelPauseSubMenuSettings.TextSliderCameraFOV;
		_textComponentSliderCameraFOV = viewModelPauseSubMenuSettings.TextSliderCameraFOV.GetComponent<TextMeshProUGUI>();

		_sliderScreenBrightness = viewModelPauseSubMenuSettings.SliderScreenBrightness;
		_sliderComponentScreenBrightness = viewModelPauseSubMenuSettings.SliderScreenBrightness.GetComponent<Slider>();
		_sliderComponentScreenBrightness.minValue = _MIN_VALUE_SCREEN_BRIGHTNESS;
		_sliderComponentScreenBrightness.maxValue = _MAX_VALUE_SCREEN_BRIGHTNESS;
		_sliderComponentScreenBrightness.onValueChanged.AddListener(SetScreenBrightness);
		_textNumberSliderScreenBrightness = viewModelPauseSubMenuSettings.NumberSliderScreenBrightness;
		_textComponentNumberSliderScreenBrightness = viewModelPauseSubMenuSettings.NumberSliderScreenBrightness.GetComponent<TextMeshProUGUI>();
		_textSliderScreenBrightness = viewModelPauseSubMenuSettings.TextSliderScreenBrightness;
		_textComponentSliderScreenBrightness = viewModelPauseSubMenuSettings.TextSliderScreenBrightness.GetComponent<TextMeshProUGUI>();

		_buttonGameDifficulty = viewModelPauseSubMenuSettings.ButtonGameDifficulty;
		_buttonComponentGameDifficulty = viewModelPauseSubMenuSettings.ButtonGameDifficulty.GetComponent<Button>();
		_buttonComponentGameDifficulty.onClick.AddListener(() => OpenSubMenuChooseGameDifficulty());
		_textButtonGameDifficulty = viewModelPauseSubMenuSettings.TextButtonGameDifficulty;
		_textComponentButtonGameDifficulty = viewModelPauseSubMenuSettings.TextButtonGameDifficulty.GetComponent<TextMeshProUGUI>();
		_textButtonDifficultyNormal = viewModelPauseSubMenuSettings.TextButtonDifficultyNormal;
		_textComponentButtonDifficultyNormal = viewModelPauseSubMenuSettings.TextButtonDifficultyNormal.GetComponent<TextMeshProUGUI>();

		_toggleShowIngameHints = viewModelPauseSubMenuSettings.ToggleShowIngameHints;
		_toggleComponentShowIngameHints = viewModelPauseSubMenuSettings.ToggleShowIngameHints.GetComponent<Toggle>();
		_toggleComponentShowIngameHints.onValueChanged.AddListener(SetShowIngameTutorials);
		_textToggleShowIngameHints = viewModelPauseSubMenuSettings.TextToggleShowIngameHints;
		_textComponentToggleShowIngameHints = viewModelPauseSubMenuSettings.TextToggleShowIngameHints.GetComponent<TextMeshProUGUI>();

		_toggleShowBlood = viewModelPauseSubMenuSettings.ToggleShowBlood;
		_toggleComponentShowBlood = viewModelPauseSubMenuSettings.ToggleShowBlood.GetComponent<Toggle>();
		_toggleComponentShowBlood.onValueChanged.AddListener(SetShowBlood);
		_textToggleShowBlood = viewModelPauseSubMenuSettings.TextToggleShowBlood;
		_textComponentToggleShowBlood = viewModelPauseSubMenuSettings.TextToggleShowBlood.GetComponent<TextMeshProUGUI>();

		_gameController.OnActivateMainMenuEndGameTitlesActive += () => OnCameraFOVchanged?.Invoke(60, _MIN_VALUE_CAMERA_FOV, _MAX_VALUE_CAMERA_FOV);
	
		_localizationManager.OnLanguageChanged += ChangeLanguage;
		_playerPrefsSettingsController.OnApplySettingsSectionGeneralPlayerPrefs += ApplySystemLoadedSettings;

		Debug.Log("SettingsSectionGeneralController Initialized");
	}

	private void Update()
	{
		if (_inputDevice.GetKeyPauseMenu() && _menuManager.PauseMenuLevel.Count == 3 && !_menuManager.IsConfirmationOnExitToMainMenuOpened && !_pausedMenuController.IsPauseConfirmMenuOpened)
		{
			CloseSubMenuChooseGameDifficulty();
		}
	}

	public void SaveSettingsGeneral()
	{
		var currentData = new PlayerPrefsSafefile();

		OnSaveCameraSettingsData?.Invoke();

		currentData.CameraFOV = CurrentValueCameraFOV;
		currentData.ScreenBrightness = _currentValueScreenBrightness;
		currentData.FPSlimit = _currentFPSlimit;
		currentData.WeaponWheelType = _currentWeaponWheelMenuType.ToString();
		currentData.ShowIngameTutorials = _toggleComponentShowIngameHints.isOn;
		currentData.ShowBlood = _toggleComponentShowBlood.isOn;

		_playerPrefsSettingsController.SaveSettingsGeneral(currentData);
	}

	public void ApplySystemLoadedSettings(PlayerPrefsSafefile data)
	{
		SetFPSlimit(data, data.FPSlimit);

		//Debug.Log(data.WeaponWheelType.ToString());

		if (data.WeaponWheelType == MenuWeaponWheelTypes._2D.ToString())
		{
			SetWeaponWheelType(0);
		}
		else
		{
			SetWeaponWheelType(1);
		}

		SetCameraFOV(data.CameraFOV);
		_sliderComponentCameraFOV.value = data.CameraFOV;
		CurrentValueCameraFOV = data.CameraFOV;
		SetScreenBrightness(data.ScreenBrightness);
		_sliderComponentScreenBrightness.value = data.ScreenBrightness;
		_currentValueScreenBrightness = data.ScreenBrightness;
		SetShowIngameTutorials(data.ShowIngameTutorials);
		SetShowBlood(data.ShowBlood);
	}

	public void ResetSettingsGeneral()
	{
		_playerPrefsSettingsController.ResetSettingsGeneral();

		PlayerPrefsSafefile defaultData = new PlayerPrefsSafefile
		{
			FPSlimit = 60,
			WeaponWheelType = MenuWeaponWheelTypes._2D.ToString(),
			CameraFOV = _MIN_VALUE_CAMERA_FOV,
			ScreenBrightness = _DEFAULT_VALUE_SCREEN_BRIGHTNESS,
			ShowIngameTutorials = true,
			ShowBlood = true,
		};

		_playerPrefsSettingsController.SaveSettingsGeneral(defaultData);

		SetFPSlimit(defaultData, 60);

		SetWeaponWheelType(0);

		SetCameraFOV(_MIN_VALUE_CAMERA_FOV);
		_sliderComponentCameraFOV.value = _MIN_VALUE_CAMERA_FOV;
		SetScreenBrightness(_DEFAULT_VALUE_SCREEN_BRIGHTNESS);
		_sliderComponentScreenBrightness.value = _DEFAULT_VALUE_SCREEN_BRIGHTNESS;
		SetShowIngameTutorials(true);
		SetShowBlood(true);
	}

	public void SetScreenResolution(int dropdownScreenResolutionSlot)
	{
		if (dropdownScreenResolutionSlot == 0)
		{
			if (_bootstrap.OperationSystem == OperationSystemsEnum.Windows || _bootstrap.OperationSystem == OperationSystemsEnum.Linux)
			{
				Screen.SetResolution(3840, 2160, Screen.fullScreen);
			}
			if (_bootstrap.OperationSystem == OperationSystemsEnum.Windows)
			{
				Screen.SetResolution(3456, 2234, Screen.fullScreen); // 16 inches
			}
		}
		else if (dropdownScreenResolutionSlot == 1)
		{
			if (_bootstrap.OperationSystem == OperationSystemsEnum.Windows || _bootstrap.OperationSystem == OperationSystemsEnum.Linux)
			{
				Screen.SetResolution(2560, 1440, Screen.fullScreen);
			}
			if (_bootstrap.OperationSystem == OperationSystemsEnum.Windows)
			{
				Screen.SetResolution(3024, 1964, Screen.fullScreen); // 14 inches
			}
		}
		else if (dropdownScreenResolutionSlot == 2)
		{
			if (_bootstrap.OperationSystem == OperationSystemsEnum.Windows || _bootstrap.OperationSystem == OperationSystemsEnum.Linux)
			{
				Screen.SetResolution(1920, 1080, Screen.fullScreen);
			}
			if (_bootstrap.OperationSystem == OperationSystemsEnum.Windows)
			{
				Screen.SetResolution(2560, 1664, Screen.fullScreen); // 13 inches
			}
		}
		else if (dropdownScreenResolutionSlot == 3)
		{
			Screen.SetResolution(1920, 1080, Screen.fullScreen);
		}
		else if (dropdownScreenResolutionSlot == 4)
		{
			Screen.SetResolution(1920, 1200, Screen.fullScreen);
		}
	}

	public void SetWindowType(int dropdownWindowTypeSlot)
	{
		if (dropdownWindowTypeSlot == 0)
		{
			Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
		}
		else if (dropdownWindowTypeSlot == 1)
		{
			Screen.fullScreenMode = FullScreenMode.Windowed;
		}
		else if (dropdownWindowTypeSlot == 2)
		{
			Screen.fullScreenMode = FullScreenMode.MaximizedWindow;
		}
	}

	public void SetFPSlimit(int dropdownFPSlimitSlot)
	{
		int newFPSlimit;

		if (dropdownFPSlimitSlot == 0)
		{
			newFPSlimit = 30;
		}
		else if (dropdownFPSlimitSlot == 1)
		{
			newFPSlimit = 60;
		}
		else if (dropdownFPSlimitSlot == 2)
		{
			newFPSlimit = 90;
		}
		else if (dropdownFPSlimitSlot == 3)
		{
			newFPSlimit = 144;
		}
		else
		{
			newFPSlimit = 999;
		}

		_currentFPSlimit = newFPSlimit;
		Application.targetFrameRate = newFPSlimit;
	}

	public void SetFPSlimit(PlayerPrefsSafefile data, int newFPSlimit)
	{
		if (newFPSlimit == 30)
		{
			_dropdownComponentLimitFPS.value = 0;
		}
		if (newFPSlimit == 60)
		{
			_dropdownComponentLimitFPS.value = 1;
		}
		if (newFPSlimit == 90)
		{
			_dropdownComponentLimitFPS.value = 2;
		}
		if (newFPSlimit == 144)
		{
			_dropdownComponentLimitFPS.value = 3;
		}
		if (newFPSlimit == 999)
		{
			_dropdownComponentLimitFPS.value = 4;
		}

		_currentFPSlimit = newFPSlimit;
		Application.targetFrameRate = newFPSlimit;
	}

	public void SetHUDType(int dropdownHUDTypeSlot)
	{
		if (dropdownHUDTypeSlot == 0)
		{
			OnHUDfull?.Invoke();
		}
		else if (dropdownHUDTypeSlot == 1)
		{
			OnHUDdialoguesOnly?.Invoke();	
		}
		else if (dropdownHUDTypeSlot == 2)
		{
			OnHUDdialoguesHide?.Invoke();
		}
		else if (dropdownHUDTypeSlot == 3)
		{
			OnHUDturnOff?.Invoke();
		}
	}

	public void SetWeaponWheelType(int dropdownWeaponWheelTypeSlot)
	{
		if (dropdownWeaponWheelTypeSlot == 0)
		{
			_bootstrap.ChangeWeaponWheelType(MenuWeaponWheelTypes._2D);

			_currentWeaponWheelMenuType = MenuWeaponWheelTypes._2D;

			_dropdownComponentWeaponWheelType.value = 0;
		}
		else if (dropdownWeaponWheelTypeSlot == 1)
		{
			_bootstrap.ChangeWeaponWheelType(MenuWeaponWheelTypes._3D);

			_currentWeaponWheelMenuType = MenuWeaponWheelTypes._3D;

			_dropdownComponentWeaponWheelType.value = 1;
		}
	}

	public void SetCameraFOV(float newCameraFOV)
	{
		CurrentValueCameraFOV = newCameraFOV;

		_textComponentNumberSliderCameraFOV.text = ((int)newCameraFOV).ToString();

		if (!_gameController.IsMainMenuOrEndGameTitlesActive)
		{
			OnCameraFOVchanged?.Invoke(newCameraFOV, _MIN_VALUE_CAMERA_FOV, _MAX_VALUE_CAMERA_FOV);
		}
		else
		{
			OnCameraFOVchanged?.Invoke(60, _MIN_VALUE_CAMERA_FOV, _MAX_VALUE_CAMERA_FOV);
		}
	}

	public void GetCameraCurrentFOV(float FOV)
	{
		CurrentValueCameraFOV = FOV;
	}

	public void SetScreenBrightness(float newScreenBrightness)
	{
		_currentValueScreenBrightness = newScreenBrightness;
		_textComponentNumberSliderScreenBrightness.text = ((int)newScreenBrightness).ToString();

		OnScreenBrightnessChanged?.Invoke((int)newScreenBrightness);
	}

	private void OpenSubMenuChooseGameDifficulty()
	{
		Debug.Log("OPEN DIFFICULTY");
		_menuManager.PushPauseMenuLevel();
		_pauseSubMenuSettingsController.HideSettingsSubMenuCanvas();
		OnOpenSubMenuGameDifficulty?.Invoke();
	}

	public void CloseSubMenuChooseGameDifficulty()
	{
		Debug.Log("CLOSE DIFFICULTY");
		_menuManager.PopPauseMenuLevel();
		_pauseSubMenuSettingsController.ShowSettingsSubMenuCanvas();
		OnCloseSubMenuGameDifficulty?.Invoke();
	}

	public void SetShowIngameTutorials(bool isOn)
	{
		if (isOn)
		{
			AreIngameTutorialsEnabled = true;
		}
		else
		{
			AreIngameTutorialsEnabled = false;
		}

		_toggleComponentShowIngameHints.isOn = isOn;
	}

	public void SetShowBlood(bool isOn)
	{
		if (isOn)
		{
			OnShowBlood?.Invoke();
		}
		else
		{
			OnHideBlood?.Invoke();
		}

		_toggleComponentShowBlood.isOn = isOn;
	}

	private void ChangeLanguage(LocalizationManager localizationManager)
	{
		_localizationManager = localizationManager;

		_textComponentDropdownScreenResolution.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_TextDropdownScreenResolution");

		List<string> dropdownWindowTypelocalizedOptions = new List<string>
		{
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownWindowTypeFullscreen"),
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownWindowTypeBorderlessWindowed"),
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownWindowTypeWindowed"),
		};
		_dropdownComponentWindowType.ClearOptions();
		_dropdownComponentWindowType.AddOptions(dropdownWindowTypelocalizedOptions);
		_textComponentDropdownWindowType.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_TextDropdownWindowType");

		List<string> dropdownLimitFPSlocalizedOptions = new List<string>
		{
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownLimitFPS30"),
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownLimitFPS60"),
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownLimitFPS90"),
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownLimitFPS144"),
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownLimitFPSunlimited")
		};
		_dropdownComponentLimitFPS.ClearOptions();
		_dropdownComponentLimitFPS.AddOptions(dropdownLimitFPSlocalizedOptions);
		_textComponentDropdownLimitFPS.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_TextDropdownFPSlimit");

		List<string> dropdownHUDTypelocalizedOptions = new List<string>
		{
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownHUDTypeFull"),
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownHUDTypeDialoguesOnly"),
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownHUDTypeDialoguesTurnOff"),
			_localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_DropdownHUDTypeTurnedOff")
		};
		_dropdownComponentHUDType.ClearOptions();
		_dropdownComponentHUDType.AddOptions(dropdownHUDTypelocalizedOptions);
		_textComponentDropdownHUDType.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_TextDropdownHUDType");

		_textComponentDropdownWeaponWheelType.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_TextDropdownWeaponWheelType");

		_textComponentSliderCameraFOV.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_TextSliderCameraFOV");

		_textComponentSliderScreenBrightness.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_TextSliderScreenBrightness");

		_textComponentButtonGameDifficulty.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_TextButtonShowIngameHints");
		_textComponentButtonDifficultyNormal.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_ButtonDifficultyNormal");

		_textComponentToggleShowIngameHints.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_TextToggleShowIngameHints");

		_textComponentToggleShowBlood.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGeneral_TextToggleShowBlood");
	}
}