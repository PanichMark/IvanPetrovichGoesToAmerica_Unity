using UnityEngine;

public class ViewModelMenuPause : ViewModelAbstract
{
	public GameObject[] ButtonsPauseMenu;
	public GameObject[] TextButtonsPauseMenu;

	public GameObject TextDeathMessage;

	public ViewModelMenuPause(Bootstrap bootstrap, GameObject canvas)
	{
		ButtonsPauseMenu = new[]
		{
			bootstrap.FindDeepGameObject(canvas, "ButtonPauseMenuResume"),
			bootstrap.FindDeepGameObject(canvas, "ButtonPauseMenuSave"),
			bootstrap.FindDeepGameObject(canvas, "ButtonPauseMenuLoad"),
			bootstrap.FindDeepGameObject(canvas, "ButtonPauseMenuAppearance"),
			bootstrap.FindDeepGameObject(canvas, "ButtonPauseMenuTutorial"),
			bootstrap.FindDeepGameObject(canvas, "ButtonPauseMenuSettings"),
			bootstrap.FindDeepGameObject(canvas, "ButtonPauseMenuExitToMainMenu")
		};
		TextButtonsPauseMenu = new[]
		{
			bootstrap.FindDeepGameObject(canvas, "TextButtonPauseMenuResume"),
			bootstrap.FindDeepGameObject(canvas, "TextButtonPauseMenuSave"),
			bootstrap.FindDeepGameObject(canvas, "TextButtonPauseMenuLoad"),
			bootstrap.FindDeepGameObject(canvas, "TextButtonPauseMenuAppearance"),
			bootstrap.FindDeepGameObject(canvas, "TextButtonPauseMenuTutorial"),
			bootstrap.FindDeepGameObject(canvas, "TextButtonPauseMenuSettings"),
			bootstrap.FindDeepGameObject(canvas, "TextButtonPauseMenuExitToMainMenu")
		};

		TextDeathMessage = bootstrap.FindDeepGameObject(canvas, "TextDeathMessage");
	}
}