using UnityEngine;

public class ViewModelMenuPauseSubmenuSettingsSectionAudio : ViewModelAbstract
{
	public GameObject[] ButtonsChangeLanguage = new GameObject[2];
	public GameObject TextChangeLanguage;

	public GameObject SliderVolumeGeneral;
	public GameObject NumberSliderVolumeGeneral;
	public GameObject TextSliderVolumeGeneral;

	public GameObject SliderVolumeEnvironment;
	public GameObject NumberSliderVolumeEnvironment;
	public GameObject TextSliderVolumeEnvironment;

	public GameObject SliderVolumeEffects;
	public GameObject NumberSliderVolumeEffects;
	public GameObject TextSliderVolumeEffects;

	public GameObject SliderVolumeVoices;
	public GameObject NumberSliderVolumeVoices;
	public GameObject TextSliderVolumeVoices;

	public GameObject SliderVolumeMusicAmbience;
	public GameObject NumberSliderVolumeMusicAmbience;
	public GameObject TextSliderVolumeMusicAmbience;

	public GameObject SliderVolumeMusicIngame;
	public GameObject NumberSliderVolumeMusicIngame;
	public GameObject TextSliderVolumeMusicIngame;

	public ViewModelMenuPauseSubmenuSettingsSectionAudio(GameObject canvas)
	{
		ButtonsChangeLanguage[0] = FindDeepGameObject(canvas, "ButtonChangeLanguageRussian");
		ButtonsChangeLanguage[1] = FindDeepGameObject(canvas, "ButtonChangeLanguageEnglish");

		TextChangeLanguage = FindDeepGameObject(canvas, "TextChangeLanguage");

		SliderVolumeGeneral = FindDeepGameObject(canvas, "SliderVolumeGeneral");
		NumberSliderVolumeGeneral = FindDeepGameObject(canvas, "NumberVolumeGeneral");
		TextSliderVolumeGeneral = FindDeepGameObject(canvas, "TextVolumeGeneral");

		SliderVolumeEnvironment = FindDeepGameObject(canvas, "SliderVolumeEnvironment");
		NumberSliderVolumeEnvironment = FindDeepGameObject(canvas, "NumberVolumeEnvironment");
		TextSliderVolumeEnvironment = FindDeepGameObject(canvas, "TextVolumeEnvironment");

		SliderVolumeEffects = FindDeepGameObject(canvas, "SliderVolumeEffects");
		NumberSliderVolumeEffects = FindDeepGameObject(canvas, "NumberVolumeEffects");
		TextSliderVolumeEffects = FindDeepGameObject(canvas, "TextVolumeEffects");

		SliderVolumeVoices = FindDeepGameObject(canvas, "SliderVolumeVoices");
		NumberSliderVolumeVoices = FindDeepGameObject(canvas, "NumberVolumeVoices");
		TextSliderVolumeVoices = FindDeepGameObject(canvas, "TextVolumeVoices");

		SliderVolumeMusicAmbience = FindDeepGameObject(canvas, "SliderVolumeMusicAmbience");
		NumberSliderVolumeMusicAmbience = FindDeepGameObject(canvas, "NumberVolumeMusicAmbience");
		TextSliderVolumeMusicAmbience = FindDeepGameObject(canvas, "TextVolumeMusicAmbience");

		SliderVolumeMusicIngame = FindDeepGameObject(canvas, "SliderVolumeMusicIngame");
		NumberSliderVolumeMusicIngame = FindDeepGameObject(canvas, "NumberVolumeMusicIngame");
		TextSliderVolumeMusicIngame = FindDeepGameObject(canvas, "TextVolumeMusicIngame");
	}
}