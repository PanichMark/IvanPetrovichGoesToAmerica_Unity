using UnityEngine;

public class ViewModelLoadingScreen : ViewModelAbstract
{
	public GameObject ImageScene;

	public GameObject LoadingScreenInfo;

	public GameObject TextMissionName;
	public GameObject TextSceneName;
	public GameObject TextSceneDescription;
	public GameObject TextLoadingIsReady;
	public GameObject BackgroundLoadingIsReady;

	public GameObject SliderSceneLoadingStatus;

	public ViewModelLoadingScreen(GameObject canvas)
	{
		LoadingScreenInfo = FindDeepGameObject(canvas, "LoadingScreenInfo");

		ImageScene = FindDeepGameObject(canvas, "ImageScene");

		TextMissionName = FindDeepGameObject(canvas, "TextMissionName");
		TextSceneName = FindDeepGameObject(canvas, "TextSceneName");
		TextSceneDescription = FindDeepGameObject(canvas, "TextSceneDescription");
		TextLoadingIsReady = FindDeepGameObject(canvas, "TextLoadingIsReady");
		BackgroundLoadingIsReady = FindDeepGameObject(canvas, "BackgroundLoadingIsReady");

		SliderSceneLoadingStatus = FindDeepGameObject(canvas, "SliderSceneLoadingStatus");
	}
}
