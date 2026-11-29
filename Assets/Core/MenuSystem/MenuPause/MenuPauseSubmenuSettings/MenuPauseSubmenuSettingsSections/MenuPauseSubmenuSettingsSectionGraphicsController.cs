using System.Drawing;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class MenuPauseSubmenuSettingsSectionGraphicsController : MonoBehaviour
{
	private LocalizationManager _localizationManager;

	private GameObject _textSectionGraphicsMessage;
	private TextMeshProUGUI _textComponentSectionGraphicsMessage;

	private GameScenesManager _gameScenesManager;

	private GameObject _toggleTurnOnShadows;
	private TextMeshProUGUI _textToggleTurnOnShadows;
	private GameObject _toggleTurnOnSSAO;
	private TextMeshProUGUI _textTurnOnSSAO;
	private Light _gameplayDirectionalLight;
	private UniversalRendererData _rendererFirstPerson;
	private UniversalRendererData _rendererMain;

	private Toggle _toggleComponentTurnOnShadows;
	private Toggle _toggleComponentTurnOnSSAO;

	private bool _turnOnShadows;
	private bool _turnOnSSAO;

	//public delegate void SavePlayerPrefsSettingsEventHandler(PlayerPrefsData data);
	//public event SavePlayerPrefsSettingsEventHandler OnSaveSettingsGraphicsData;

	//public delegate void ResetPlayerPrefsSettingsEventHandler();
	//public event ResetPlayerPrefsSettingsEventHandler OnResetSettingsGraphicsData;

	private PlayerPrefsSettingsController _playerPrefsSettingsController;

	private Bootstrap _bootstrap;


	public void Initialize(
		Bootstrap bootstrap,
		LocalizationManager localizationManager,
		PlayerPrefsSettingsController playerPrefsSettingsController,
		GameScenesManager gameScenesManager,
		ViewModelMenuPauseSubmenuSettingsSectionGraphics viewModelPauseSubMenuSettingsSectionGraphics)
	{
		_bootstrap = bootstrap;
		_gameScenesManager = gameScenesManager;
		_rendererMain = _bootstrap.GameData.RendererMain;
		_rendererFirstPerson = bootstrap.GameData.RendererFirstPerson;
		_localizationManager = localizationManager;
		_playerPrefsSettingsController = playerPrefsSettingsController;

		_textSectionGraphicsMessage = viewModelPauseSubMenuSettingsSectionGraphics.TextSectionGraphicsMessage;
		_textComponentSectionGraphicsMessage = viewModelPauseSubMenuSettingsSectionGraphics.TextSectionGraphicsMessage.GetComponent<TextMeshProUGUI>();

		_toggleTurnOnShadows = viewModelPauseSubMenuSettingsSectionGraphics.ToggleTurnOnShadows;
		_toggleComponentTurnOnShadows = viewModelPauseSubMenuSettingsSectionGraphics.ToggleTurnOnShadows.GetComponent<Toggle>();
		_textToggleTurnOnShadows = viewModelPauseSubMenuSettingsSectionGraphics.TextToggleTurnOnShadows.GetComponent<TextMeshProUGUI>();
		_toggleTurnOnSSAO = viewModelPauseSubMenuSettingsSectionGraphics.ToggleTurnOnSSAO;
		_toggleComponentTurnOnSSAO = viewModelPauseSubMenuSettingsSectionGraphics.ToggleTurnOnSSAO.GetComponent<Toggle>();
		_textTurnOnSSAO = viewModelPauseSubMenuSettingsSectionGraphics.TextToggleTurnOnSSAO.GetComponent<TextMeshProUGUI>();

		_localizationManager.OnLanguageChanged += ChangeLanguage;
		ChangeLanguage(_localizationManager);

		_gameScenesManager.OnEndLoadingGameplayScene += SetNewGameplaySceneLightComponent;
		_gameScenesManager.OnEndLoadingMainMenuScene += SetNewGameplaySceneLightComponent;

		_playerPrefsSettingsController.OnApplySettingsSectionGraphicsPlayerPrefs += ApplySystemLoadedSettings;

		_toggleComponentTurnOnShadows.onValueChanged.AddListener(OnShadowsToggleChanged);
		_toggleComponentTurnOnSSAO.onValueChanged.AddListener(OnSSAOToggleChanged);

		Debug.Log("SettingsSectionGraphicsController Initialized");
	}

	public void SaveSettingsGraphics()
	{
		var currentData = new PlayerPrefsSafefile();

		currentData.TurnOnShadows = _turnOnShadows;
		currentData.TurnOnSSAO = _turnOnSSAO;

		_playerPrefsSettingsController.SaveSettingsGraphics(currentData);
	}

	public void ApplySystemLoadedSettings(PlayerPrefsSafefile data)
	{
		OnShadowsToggleChanged(data.TurnOnShadows);
		OnSSAOToggleChanged(data.TurnOnSSAO);
	}

	public void ResetSettingsGraphics()
	{
		PlayerPrefsSafefile defaultData = new PlayerPrefsSafefile
		{
			TurnOnShadows = true,
			TurnOnSSAO = true,
		};

		_playerPrefsSettingsController.SaveSettingsGraphics(defaultData);

		OnShadowsToggleChanged(true);
		OnSSAOToggleChanged(true);
	}

	private void SetNewGameplaySceneLightComponent()
	{
		_gameplayDirectionalLight = GameObject.Find("### SCENE IMPORTANT ###/Directional Light").GetComponent<Light>();
	}

	private void OnShadowsToggleChanged(bool isOn)
	{
		_turnOnShadows = isOn;

		if (isOn)
		{
			_gameplayDirectionalLight.shadows = LightShadows.Soft;
		}
		else
		{
			_gameplayDirectionalLight.shadows = LightShadows.None;
		}

		_toggleComponentTurnOnShadows.isOn = isOn;
	}

	private void OnSSAOToggleChanged(bool isOn)
	{
		_turnOnSSAO = isOn;

		_rendererMain.rendererFeatures[0].SetActive(isOn);
		_rendererFirstPerson.rendererFeatures[0].SetActive(isOn);

		_toggleComponentTurnOnSSAO.isOn = isOn;
	}

	private void ChangeLanguage(LocalizationManager localizationManager)
	{
		_localizationManager = localizationManager;

		_textComponentSectionGraphicsMessage.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGraphics_Message");

		_textToggleTurnOnShadows.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGraphics_TextToggleTurnOnShadows");
		_textTurnOnSSAO.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_SectionGraphics_TextToggleTurnOnSSAO");
	}

	private void OnApplicationQuit()
	{
		//this is so in Edit mode SSAO is always ON

		_rendererMain.rendererFeatures[0].SetActive(true);
		_rendererFirstPerson.rendererFeatures[0].SetActive(true);
	}
}