using UnityEngine;

public class ViewModelMenuPause : ViewModelAbstract
{
	public GameObject[] ButtonsPauseMenu;
	public GameObject[] TextButtonsPauseMenu;

	public GameObject TextDeathMessage;

	public ViewModelMenuPause(GameObject canvas)
	{
		ButtonsPauseMenu = new[]
		{
			FindDeepGameObject(canvas, "ButtonPauseMenuResume"),
			FindDeepGameObject(canvas, "ButtonPauseMenuSave"),
			FindDeepGameObject(canvas, "ButtonPauseMenuLoad"),
			FindDeepGameObject(canvas, "ButtonPauseMenuAppearance"),
			FindDeepGameObject(canvas, "ButtonPauseMenuTutorial"),
			FindDeepGameObject(canvas, "ButtonPauseMenuSettings"),
			FindDeepGameObject(canvas, "ButtonPauseMenuExitToMainMenu")
		};
		TextButtonsPauseMenu = new[]
		{
			FindDeepGameObject(canvas, "TextButtonPauseMenuResume"),
			FindDeepGameObject(canvas, "TextButtonPauseMenuSave"),
			FindDeepGameObject(canvas, "TextButtonPauseMenuLoad"),
			FindDeepGameObject(canvas, "TextButtonPauseMenuAppearance"),
			FindDeepGameObject(canvas, "TextButtonPauseMenuTutorial"),
			FindDeepGameObject(canvas, "TextButtonPauseMenuSettings"),
			FindDeepGameObject(canvas, "TextButtonPauseMenuExitToMainMenu")
		};

		TextDeathMessage = FindDeepGameObject(canvas, "TextDeathMessage");
	}
}