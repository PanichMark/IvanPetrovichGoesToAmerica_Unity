using UnityEngine;

public class ViewModelMenuMainChooseMission : ViewModelAbstract
{
	public GameObject TextMainMenuChooseMission;

	public GameObject[] Missions = new GameObject[2];
	public GameObject[] TextsMissionsNames = new GameObject[2];
	public GameObject[] TextsScenesNames = new GameObject[2];

	public GameObject ButtonCloseMainMenuChooseMission;
	public GameObject TextButtonCloseMainMenuChooseMission;

	public ViewModelMenuMainChooseMission(GameObject canvas)
	{
		TextMainMenuChooseMission = FindDeepGameObject(canvas, "TextMainMenuChooseMission");

		for (int i = 0; i < Missions.Length; i++)
		{
			string missions = "Mission0." + (i + 2);
			string textsMissionsNames = "TextMissionName";
			string textsScenesNames = "TextSceneName";

			Missions[i] = FindDeepGameObject(canvas, missions);
			TextsMissionsNames[i] = FindDeepGameObject(Missions[i], textsMissionsNames);
			TextsScenesNames[i] = FindDeepGameObject(Missions[i], textsScenesNames);
		}

		ButtonCloseMainMenuChooseMission = FindDeepGameObject(canvas, "ButtonCloseMainMenuChooseMission");
		TextButtonCloseMainMenuChooseMission = FindDeepGameObject(canvas, "TextButtonCloseMainMenuChooseMission");
	}
}
