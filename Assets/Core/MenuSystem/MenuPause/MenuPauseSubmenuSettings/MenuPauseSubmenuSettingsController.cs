using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuPauseSubmenuSettingsController : MonoBehaviour
{
	private LocalizationManager _localizationManager;
	private MenuPauseController _pauseMenuController;

	private GameObject _canvasPauseSubMenuSettings;

	private GameObject _buttonSaveSettings;
	private Button _buttonComponentSaveSettings;
	private GameObject _textButtonSaveSettings;
	private TextMeshProUGUI _textComponentButtonSaveSettings;

	private GameObject _buttonResetSettings;
	private Button _buttonComponentResetSettings;
	private GameObject _textButtonResetSettings;
	private TextMeshProUGUI _textComponentButtonResetSettings;

	private GameObject _buttonClosePauseSubMenuSettings;
	private Button _buttonComponentClosePauseSubMenuSettings;
	private GameObject _textButtonClosePauseSubMenuSettings;
	private TextMeshProUGUI _textComponentButtonClosePauseSubMenuSettings;

	private GameObject _subSettingsSectionGeneral;
	private GameObject _buttonSubSettingsSectionGeneral;
	private Button _buttonComponentSubSettingsSectionGeneral;
	private GameObject _textButtonSubSettingsSectionGeneral;
	private TextMeshProUGUI _textComponentButtonSubSettingsSectionGeneral;

	private GameObject _subSettingsSectionControls;
	private GameObject _buttonSubSettingsSectionControls;
	private Button _buttonComponentSubSettingsSectionControls;
	private GameObject _textButtonSubSettingsSectionControls;
	private TextMeshProUGUI _textComponentButtonSubSettingsSectionControls;

	private GameObject _subSettingsSectionGraphics;
	private GameObject _buttonSubSettingsSectionGraphics;
	private Button _buttonComponentSubSettingsSectionGraphics;
	private GameObject _textButtonSubSettingsSectionGraphics;
	private TextMeshProUGUI _textComponentButtonSubSettingsSectionGraphics;

	private GameObject _subSettingsSectionAudio;
	private GameObject _buttonSubSettingsSectionAudio;
	private Button _buttonComponentSubSettingsSectionAudio;
	private GameObject _textButtonSubSettingsSectionAudio;
	private TextMeshProUGUI _textComponentButtonSubSettingsSectionAudio;

	private string _currentOpenedSubSettingsSection;
	private bool _isPauseSubMenuSettingsOpened;

	public delegate void ConfirmChangeSettingsEventHandler();
	public event ConfirmChangeSettingsEventHandler OnRequestSaveSettingsGeneralConfirmation;
	public event ConfirmChangeSettingsEventHandler OnRequestResetSettingsGeneralConfirmation;
	public event ConfirmChangeSettingsEventHandler OnRequestSaveSettingsControlsConfirmation;
	public event ConfirmChangeSettingsEventHandler OnRequestResetSettingsControlsConfirmation;
	public event ConfirmChangeSettingsEventHandler OnRequestSaveSettingsGraphicsConfirmation;
	public event ConfirmChangeSettingsEventHandler OnRequestResetSettingsGraphicsConfirmation;
	public event ConfirmChangeSettingsEventHandler OnRequestSaveSettingsAudioConfirmation;
	public event ConfirmChangeSettingsEventHandler OnRequestResetSettingsAudioConfirmation;

	public void Initialize(
		LocalizationManager localizationManager,
		MenuPauseController pauseMenuController,
		GameObject canvasPauseSubMenuSettings,
		ViewModelMenuPauseSubmenuSettings viewModelPauseSubMenuSettings)
	{
		_localizationManager = localizationManager;
		_pauseMenuController = pauseMenuController;

		_canvasPauseSubMenuSettings = canvasPauseSubMenuSettings;

		_buttonSaveSettings = viewModelPauseSubMenuSettings.ButtonSaveGameSettings;
		_buttonComponentSaveSettings = viewModelPauseSubMenuSettings.ButtonSaveGameSettings.GetComponent<Button>();
		_buttonComponentSaveSettings.onClick.AddListener(() =>
		{
			if (_currentOpenedSubSettingsSection == MenuPauseSubmenuSettingsSectionTypes.General.ToString())
			{
				OnRequestSaveSettingsGeneralConfirmation();
			}
			if (_currentOpenedSubSettingsSection == MenuPauseSubmenuSettingsSectionTypes.Controls.ToString())
			{
				OnRequestSaveSettingsControlsConfirmation();
			}
			if (_currentOpenedSubSettingsSection == MenuPauseSubmenuSettingsSectionTypes.Graphics.ToString())
			{
				OnRequestSaveSettingsGraphicsConfirmation();
			}
			if (_currentOpenedSubSettingsSection == MenuPauseSubmenuSettingsSectionTypes.Audio.ToString())
			{
				OnRequestSaveSettingsAudioConfirmation();
			}
		});
		_textButtonSaveSettings = viewModelPauseSubMenuSettings.TextButtonSaveGameSettings;
		_textComponentButtonSaveSettings = viewModelPauseSubMenuSettings.TextButtonSaveGameSettings.GetComponent<TextMeshProUGUI>();

		_buttonResetSettings = viewModelPauseSubMenuSettings.ButtonResetGameSettings;
		_buttonComponentResetSettings = viewModelPauseSubMenuSettings.ButtonResetGameSettings.GetComponent<Button>();
		_buttonComponentResetSettings.GetComponent<Button>().onClick.AddListener(() =>
		{
			if (_currentOpenedSubSettingsSection == MenuPauseSubmenuSettingsSectionTypes.General.ToString())
			{
				OnRequestResetSettingsGeneralConfirmation();
			}
			if (_currentOpenedSubSettingsSection == MenuPauseSubmenuSettingsSectionTypes.Controls.ToString())
			{
				OnRequestResetSettingsControlsConfirmation();
			}
			if (_currentOpenedSubSettingsSection == MenuPauseSubmenuSettingsSectionTypes.Graphics.ToString())
			{
				OnRequestResetSettingsGraphicsConfirmation();
			}
			if (_currentOpenedSubSettingsSection == MenuPauseSubmenuSettingsSectionTypes.Audio.ToString())
			{
				OnRequestResetSettingsAudioConfirmation();
			}
		});
		_textButtonResetSettings = viewModelPauseSubMenuSettings.TextButtonResetGameSettings;
		_textComponentButtonResetSettings = viewModelPauseSubMenuSettings.TextButtonResetGameSettings.GetComponent<TextMeshProUGUI>();

		_buttonClosePauseSubMenuSettings = viewModelPauseSubMenuSettings.ButtonClosePauseSubMenuSettings;
		_buttonComponentClosePauseSubMenuSettings = viewModelPauseSubMenuSettings.ButtonClosePauseSubMenuSettings.GetComponent<Button>();
		_buttonComponentClosePauseSubMenuSettings.onClick.AddListener(() => _pauseMenuController.ClosePauseSubMenu());
		_textButtonClosePauseSubMenuSettings = viewModelPauseSubMenuSettings.TextButtonClosePauseSubMenuSettings;
		_textComponentButtonClosePauseSubMenuSettings = viewModelPauseSubMenuSettings.TextButtonClosePauseSubMenuSettings.GetComponent<TextMeshProUGUI>();

		_subSettingsSectionGeneral = viewModelPauseSubMenuSettings.SubSettingsSectionGeneral;
		_buttonSubSettingsSectionGeneral = viewModelPauseSubMenuSettings.ButtonSubSettingsSectionGeneral;
		_buttonComponentSubSettingsSectionGeneral = viewModelPauseSubMenuSettings.ButtonSubSettingsSectionGeneral.GetComponent<Button>();
		_buttonComponentSubSettingsSectionGeneral.onClick.AddListener(() => OpenSubSettingsSection(_subSettingsSectionGeneral));
		_textButtonSubSettingsSectionGeneral = viewModelPauseSubMenuSettings.TextButtonSubSettingsSectionGeneral;
		_textComponentButtonSubSettingsSectionGeneral = viewModelPauseSubMenuSettings.TextButtonSubSettingsSectionGeneral.GetComponent<TextMeshProUGUI>();

		_subSettingsSectionControls = viewModelPauseSubMenuSettings.SubSettingsSectionControls;
		_buttonSubSettingsSectionControls = viewModelPauseSubMenuSettings.ButtonSubSettingsSectionControls;
		_buttonComponentSubSettingsSectionControls = viewModelPauseSubMenuSettings.ButtonSubSettingsSectionControls.GetComponent<Button>();
		_buttonComponentSubSettingsSectionControls.onClick.AddListener(() => OpenSubSettingsSection(_subSettingsSectionControls));
		_textButtonSubSettingsSectionControls = viewModelPauseSubMenuSettings.TextButtonSubSettingsSectionControls;
		_textComponentButtonSubSettingsSectionControls = viewModelPauseSubMenuSettings.TextButtonSubSettingsSectionControls.GetComponent<TextMeshProUGUI>();

		_subSettingsSectionGraphics = viewModelPauseSubMenuSettings.SubSettingsSectionGraphics;
		_buttonSubSettingsSectionGraphics = viewModelPauseSubMenuSettings.ButtonSubSettingsSectionGraphics;
		_buttonComponentSubSettingsSectionGraphics = viewModelPauseSubMenuSettings.ButtonSubSettingsSectionGraphics.GetComponent<Button>();
		_buttonComponentSubSettingsSectionGraphics.onClick.AddListener(() => OpenSubSettingsSection(_subSettingsSectionGraphics));
		_textButtonSubSettingsSectionGraphics = viewModelPauseSubMenuSettings.TextButtonSubSettingsSectionGraphics;
		_textComponentButtonSubSettingsSectionGraphics = viewModelPauseSubMenuSettings.TextButtonSubSettingsSectionGraphics.GetComponent<TextMeshProUGUI>();

		_subSettingsSectionAudio = viewModelPauseSubMenuSettings.SubSettingsSectionAudio;
		_buttonSubSettingsSectionAudio = viewModelPauseSubMenuSettings.ButtonSubSettingsSectionAudio;
		_buttonComponentSubSettingsSectionAudio = viewModelPauseSubMenuSettings.ButtonSubSettingsSectionAudio.GetComponent<Button>();
		_buttonComponentSubSettingsSectionAudio.onClick.AddListener(() => OpenSubSettingsSection(_subSettingsSectionAudio));
		_textButtonSubSettingsSectionAudio = viewModelPauseSubMenuSettings.TextButtonSubSettingsSectionAudio;
		_textComponentButtonSubSettingsSectionAudio = viewModelPauseSubMenuSettings.TextButtonSubSettingsSectionAudio.GetComponent<TextMeshProUGUI>();

		_localizationManager.OnLanguageChanged += ChangeLanguage;

		_pauseMenuController.OnOpenSettingsSubMenu += () => OpenSubSettingsSection(_subSettingsSectionGeneral);
		_pauseMenuController.OnOpenSettingsSubMenu += () =>
		{
			ShowSettingsSubMenuCanvas();
			_isPauseSubMenuSettingsOpened = true;
		};
		_pauseMenuController.OnCloseAnyPauseSubMenu += () =>
		{
			HideSettingsSubMenuCanvas();
			_isPauseSubMenuSettingsOpened = false;
		};
		// do not open Settings Sub Menu while closing Confirmation menu

		Debug.Log("PauseSubMenuSettingsController Initialized");
	}

	public void ShowSettingsSubMenuCanvas()
	{
		_canvasPauseSubMenuSettings.gameObject.SetActive(true);

		Debug.Log("Opened SettingsSubMenu");
	}

	public void HideSettingsSubMenuCanvas()
	{
		if (_isPauseSubMenuSettingsOpened)
		{
			_canvasPauseSubMenuSettings.gameObject.SetActive(false);

			Debug.Log("Closed SettingsSubMenu");
		}
	}

	private void OpenSubSettingsSection(GameObject subSettingsSection)
	{
		subSettingsSection.SetActive(true);

		if (subSettingsSection == _subSettingsSectionGeneral)
		{
			CloseSubSettingsSection(_subSettingsSectionControls);
			CloseSubSettingsSection(_subSettingsSectionGraphics);
			CloseSubSettingsSection(_subSettingsSectionAudio);

			_buttonComponentSubSettingsSectionGeneral.interactable = false;

			_currentOpenedSubSettingsSection = MenuPauseSubmenuSettingsSectionTypes.General.ToString();
		}
		if (subSettingsSection == _subSettingsSectionControls)
		{
			CloseSubSettingsSection(_subSettingsSectionGeneral);
			CloseSubSettingsSection(_subSettingsSectionGraphics);
			CloseSubSettingsSection(_subSettingsSectionAudio);

			_buttonComponentSubSettingsSectionControls.interactable = false;

			_currentOpenedSubSettingsSection = MenuPauseSubmenuSettingsSectionTypes.Controls.ToString();
		}
		if (subSettingsSection == _subSettingsSectionGraphics)
		{
			CloseSubSettingsSection(_subSettingsSectionGeneral);
			CloseSubSettingsSection(_subSettingsSectionControls);
			CloseSubSettingsSection(_subSettingsSectionAudio);

			_buttonComponentSubSettingsSectionGraphics.interactable = false;

			_currentOpenedSubSettingsSection = MenuPauseSubmenuSettingsSectionTypes.Graphics.ToString();
		}
		if (subSettingsSection == _subSettingsSectionAudio)
		{
			CloseSubSettingsSection(_subSettingsSectionGeneral);
			CloseSubSettingsSection(_subSettingsSectionControls);
			CloseSubSettingsSection(_subSettingsSectionGraphics);

			_buttonComponentSubSettingsSectionAudio.interactable = false;

			_currentOpenedSubSettingsSection = MenuPauseSubmenuSettingsSectionTypes.Audio.ToString();
		}
	}

	private void CloseSubSettingsSection(GameObject subSettingsSection)
	{
		subSettingsSection.SetActive(false);

		if (subSettingsSection == _subSettingsSectionGeneral)
		{
			_buttonComponentSubSettingsSectionGeneral.interactable = true;
		}
		if (subSettingsSection == _subSettingsSectionControls)
		{
			_buttonComponentSubSettingsSectionControls.interactable = true;
		}
		if (subSettingsSection == _subSettingsSectionGraphics)
		{
			_buttonComponentSubSettingsSectionGraphics.interactable = true;
		}
		if (subSettingsSection == _subSettingsSectionAudio)
		{
			_buttonComponentSubSettingsSectionAudio.interactable = true;
		}
	}

	private void ChangeLanguage(LocalizationManager localizationManager)
	{
		_localizationManager = localizationManager;

		_textComponentButtonSaveSettings.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_ButtonSaveSettings");
		_textComponentButtonResetSettings.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_ButtonResetSettings");
		_textComponentButtonClosePauseSubMenuSettings.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_ButtonClosePauseSubMenuSettings");

		_textComponentButtonSubSettingsSectionGeneral.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_ButtonSubSettingsSectionGeneral");
		_textComponentButtonSubSettingsSectionControls.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_ButtonSubSettingsSectionControls");
		_textComponentButtonSubSettingsSectionGraphics.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_ButtonSubSettingsSectionGraphics");
		_textComponentButtonSubSettingsSectionAudio.text = _localizationManager.GetLocalizedString("UI_Menu_PauseSubMenu_Settings_ButtonSubSettingsSectionAudio");
	}
}