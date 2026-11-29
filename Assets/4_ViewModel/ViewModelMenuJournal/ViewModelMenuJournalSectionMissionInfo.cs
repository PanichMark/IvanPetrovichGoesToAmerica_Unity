using UnityEngine;

public class ViewModelMenuJournalSectionMissionInfo : ViewModelAbstract
{
	public GameObject TextMissionStep;
	public GameObject ImageMissionTarget;
	public GameObject TextMissionDescription;
	public GameObject TextMissionName;

	public GameObject MissionMaps;

	public GameObject TextMissionMapName;
	public GameObject ImageMissionMap;
	public GameObject TextMissionMapDescription;
	public GameObject ButtonNextMissionMap;
	public GameObject ButtonPreviousMissionMap;

	public GameObject TextNoMapFound;

	public ViewModelMenuJournalSectionMissionInfo(GameObject canvas)
	{
		TextMissionStep = FindDeepGameObject(canvas, "TextMissionStep");
		ImageMissionTarget = FindDeepGameObject(canvas, "ImageMissionTarget");
		TextMissionDescription = FindDeepGameObject(canvas, "TextMissionDescription");
		TextMissionName = FindDeepGameObject(canvas, "TextMissionName");

		MissionMaps = FindDeepGameObject(canvas, "MissionMaps");

		TextMissionMapName = FindDeepGameObject(canvas, "TextMissionMapName");
		ImageMissionMap = FindDeepGameObject(canvas, "ImageMissionMap");
		TextMissionMapDescription = FindDeepGameObject(canvas, "TextMissionMapDescription");
		ButtonNextMissionMap = FindDeepGameObject(canvas, "ButtonNextMissionMap");
		ButtonPreviousMissionMap = FindDeepGameObject(canvas, "ButtonPreviousMissionMap");

		TextNoMapFound = FindDeepGameObject(canvas, "TextNoMapFound");
	}
}
