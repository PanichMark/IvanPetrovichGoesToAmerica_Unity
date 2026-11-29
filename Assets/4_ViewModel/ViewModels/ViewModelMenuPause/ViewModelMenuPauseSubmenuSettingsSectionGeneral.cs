using UnityEngine;

public class ViewModelMenuPauseSubmenuSettingsSectionGeneral : ViewModelAbstract
{
	public GameObject DropdownScreenResolution;
	public GameObject TextDropdownScreenResolution;

	public GameObject DropdownWindowType;
	public GameObject TextDropdownWindowType;

	public GameObject DropdownLimitFPS;
	public GameObject TextDropdownLimitFPS;

	public GameObject DropdownHUDType;
	public GameObject TextDropdownHUDType;

	public GameObject DropdownWeaponWheelType;
	public GameObject TextDropdownWeaponWheelType;

	public GameObject SliderCameraFOV;
	public GameObject NumberSliderCameraFOV;
	public GameObject TextSliderCameraFOV;

	public GameObject SliderScreenBrightness;
	public GameObject NumberSliderScreenBrightness;
	public GameObject TextSliderScreenBrightness;

	public GameObject ButtonGameDifficulty;
	public GameObject TextButtonGameDifficulty;
	public GameObject TextButtonDifficultyNormal;

	public GameObject ToggleShowIngameHints;
	public GameObject TextToggleShowIngameHints;

	public GameObject ToggleShowBlood;
	public GameObject TextToggleShowBlood;

	public ViewModelMenuPauseSubmenuSettingsSectionGeneral(GameObject canvas)
	{
		DropdownScreenResolution = FindDeepGameObject(canvas, "DropdownScreenResolution");
		TextDropdownScreenResolution = FindDeepGameObject(canvas, "TextScreenResolution");

		DropdownWindowType = FindDeepGameObject(canvas, "DropdownWindowType");
		TextDropdownWindowType = FindDeepGameObject(canvas, "TextWindowType");

		DropdownLimitFPS = FindDeepGameObject(canvas, "DropdownLimitFPS");
		TextDropdownLimitFPS = FindDeepGameObject(canvas, "TextLimitFPS");

		DropdownHUDType = FindDeepGameObject(canvas, "DropdownHUDtype");
		TextDropdownHUDType = FindDeepGameObject(canvas, "TextHUDtype");

		DropdownWeaponWheelType = FindDeepGameObject(canvas, "DropdownWeaponWheelType");
		TextDropdownWeaponWheelType = FindDeepGameObject(canvas, "TextWeaponWheelType");

		SliderCameraFOV = FindDeepGameObject(canvas, "SliderCameraFOV");
		NumberSliderCameraFOV = FindDeepGameObject(canvas, "NumberCameraFOV");
		TextSliderCameraFOV = FindDeepGameObject(canvas, "TextCameraFOV");

		SliderScreenBrightness = FindDeepGameObject(canvas, "SliderScreenBrightness");
		NumberSliderScreenBrightness = FindDeepGameObject(canvas, "NumberScreenBrightness");
		TextSliderScreenBrightness = FindDeepGameObject(canvas, "TextScreenBrightness");

		ButtonGameDifficulty = FindDeepGameObject(canvas, "ButtonGameDifficulty");
		TextButtonGameDifficulty = FindDeepGameObject(canvas, "TextGameDifficulty");
		TextButtonDifficultyNormal = FindDeepGameObject(canvas, "TextButtonDifficultyNormal");

		ToggleShowIngameHints = FindDeepGameObject(canvas, "ToggleShowIngameHints");
		TextToggleShowIngameHints = FindDeepGameObject(canvas, "TextShowIngameHints");

		ToggleShowBlood = FindDeepGameObject(canvas, "ToggleShowBlood");
		TextToggleShowBlood = FindDeepGameObject(canvas, "TextShowBlood");
	}
}
