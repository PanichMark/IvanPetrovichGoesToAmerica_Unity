using UnityEngine;

public class ViewModelMenuPauseSubmenuSettings : ViewModelAbstract
{
	public GameObject ButtonSaveGameSettings;
	public GameObject TextButtonSaveGameSettings;

	public GameObject ButtonResetGameSettings;
	public GameObject TextButtonResetGameSettings;

	public GameObject ButtonClosePauseSubMenuSettings;
	public GameObject TextButtonClosePauseSubMenuSettings;

	public GameObject SubSettingsSectionGeneral;
	public GameObject ButtonSubSettingsSectionGeneral;
	public GameObject TextButtonSubSettingsSectionGeneral;

	public GameObject SubSettingsSectionControls;
	public GameObject ButtonSubSettingsSectionControls;
	public GameObject TextButtonSubSettingsSectionControls;

	public GameObject SubSettingsSectionGraphics;
	public GameObject ButtonSubSettingsSectionGraphics;
	public GameObject TextButtonSubSettingsSectionGraphics;

	public GameObject SubSettingsSectionAudio;
	public GameObject ButtonSubSettingsSectionAudio;
	public GameObject TextButtonSubSettingsSectionAudio;

	public ViewModelMenuPauseSubmenuSettings(GameObject canvas)
	{
		ButtonSaveGameSettings = FindDeepGameObject(canvas, "ButtonSaveGameSettings");
		TextButtonSaveGameSettings = FindDeepGameObject(canvas, "TextButtonSaveGameSettings");

		ButtonResetGameSettings = FindDeepGameObject(canvas, "ButtonResetGameSettings");
		TextButtonResetGameSettings = FindDeepGameObject(canvas, "TextButtonResetGameSettings");

		ButtonClosePauseSubMenuSettings = FindDeepGameObject(canvas, "ButtonClosePauseSubMenuSettings");
		TextButtonClosePauseSubMenuSettings = FindDeepGameObject(canvas, "TextButtonClosePauseSubMenuSettings");

		SubSettingsSectionGeneral = FindDeepGameObject(canvas, "SubSettingsSectionGeneral");
		ButtonSubSettingsSectionGeneral = FindDeepGameObject(canvas, "ButtonSubSettingsSectionGeneral");
		TextButtonSubSettingsSectionGeneral = FindDeepGameObject(canvas, "TextButtonSubSettingsSectionGeneral");

		SubSettingsSectionControls = FindDeepGameObject(canvas, "SubSettingsSectionControls");
		ButtonSubSettingsSectionControls = FindDeepGameObject(canvas, "ButtonSubSettingsSectionControls");
		TextButtonSubSettingsSectionControls = FindDeepGameObject(canvas, "TextButtonSubSettingsSectionControls");

		SubSettingsSectionGraphics = FindDeepGameObject(canvas, "SubSettingsSectionGraphics");
		ButtonSubSettingsSectionGraphics = FindDeepGameObject(canvas, "ButtonSubSettingsSectionGraphics");
		TextButtonSubSettingsSectionGraphics = FindDeepGameObject(canvas, "TextButtonSubSettingsSectionGraphics");

		SubSettingsSectionAudio = FindDeepGameObject(canvas, "SubSettingsSectionAudio");
		ButtonSubSettingsSectionAudio = FindDeepGameObject(canvas, "ButtonSubSettingsSectionAudio");
		TextButtonSubSettingsSectionAudio = FindDeepGameObject(canvas, "TextButtonSubSettingsSectionAudio");
	}
}