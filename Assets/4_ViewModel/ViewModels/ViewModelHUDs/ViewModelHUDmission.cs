using UnityEngine;

public class ViewModelHUDmission : ViewModelAbstract
{
	public GameObject HUDmission;

	public GameObject ImageMissionGoalMarker;

	public GameObject TextNewMissionGoal;
	public GameObject TextNewMissionGoalDisplay;

	public ViewModelHUDmission(GameObject canvas)
	{
		HUDmission = FindDeepGameObject(canvas, "HUDmission");

		ImageMissionGoalMarker = FindDeepGameObject(canvas, "MissionGoalMarker");

		TextNewMissionGoal = FindDeepGameObject(canvas, "TextNewMissionGoal");
		TextNewMissionGoalDisplay = FindDeepGameObject(canvas, "TextNewMissionGoalDisplay");
	}
}