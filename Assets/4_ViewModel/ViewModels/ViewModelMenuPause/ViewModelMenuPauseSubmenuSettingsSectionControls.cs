using UnityEngine;

public class ViewModelMenuPauseSubmenuSettingsSectionControls : ViewModelAbstract
{
	public GameObject SliderMouseSensitivityX;
	public GameObject NumberSliderMouseSensitivityX;
	public GameObject TextSliderMouseSensitivityX;

	public GameObject SliderMouseSensitivityY;
	public GameObject NumberSliderMouseSensitivityY;
	public GameObject TextSliderMouseSensitivityY;

	public GameObject[] InputFieldsControls = new GameObject[16];
	public GameObject[] TextControls = new GameObject[16];

	public GameObject Scrollbar;

	public ViewModelMenuPauseSubmenuSettingsSectionControls( GameObject canvas)
	{
		SliderMouseSensitivityX = FindDeepGameObject(canvas, "SliderMouseSensitivityX");
		NumberSliderMouseSensitivityX = FindDeepGameObject(canvas, "NumberMouseSensitivityX");
		TextSliderMouseSensitivityX = FindDeepGameObject(canvas, "TextMouseSensitivityX");

		SliderMouseSensitivityY = FindDeepGameObject(canvas, "SliderMouseSensitivityY");
		NumberSliderMouseSensitivityY = FindDeepGameObject(canvas, "NumberMouseSensitivityY");
		TextSliderMouseSensitivityY = FindDeepGameObject(canvas, "TextMouseSensitivityY");

		string[] inputFieldControlsNames = {
			"MoveForward",
			"MoveBackward",
			"MoveRight",
			"MoveLeft",
			"Run",
			"Jump",
			"Crouch",
			"Interact",
			"ChangeCameraView",
			"ChangeCameraShoulder",
			"WeaponWheelRightHand",
			"WeaponWheelLeftHand",
			"WeaponAttackRightHand",
			"WeaponAttackLeftHand",
			"WeaponReload",
			"LegKick"};

		for (int i = 0; i < inputFieldControlsNames.Length; i++)
		{
			InputFieldsControls[i] = FindDeepGameObject(canvas, $"KeyBinding_{inputFieldControlsNames[i]}");
		}

		for (int i = 0; i < inputFieldControlsNames.Length; i++)
		{
			TextControls[i] = FindDeepGameObject(canvas, $"TextControl{inputFieldControlsNames[i]}");
		}

		Scrollbar = FindDeepGameObject(canvas, "Scrollbar");
	}
}
