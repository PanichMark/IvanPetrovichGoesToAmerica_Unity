using UnityEngine;

public class ViewModelMenuPauseSubmenuTutorial : ViewModelAbstract
{
	public GameObject ImageTutorial;
	public GameObject TextTutorial;

	public GameObject ButtonNextTutorial;
	public GameObject ButtonPreviousTutorial;

	public GameObject ButtonClosePauseSubMenuTutorial;
	public GameObject TextButtonClosePauseSubMenuTutorial;

	public ViewModelMenuPauseSubmenuTutorial(GameObject canvas)
	{
		ImageTutorial = FindDeepGameObject(canvas, "ImageTutorial");
		TextTutorial = FindDeepGameObject(canvas, "TextTutorial");

		ButtonNextTutorial = FindDeepGameObject(canvas, "ButtonNextTutorial");
		ButtonPreviousTutorial = FindDeepGameObject(canvas, "ButtonPreviousTutorial");

		ButtonClosePauseSubMenuTutorial = FindDeepGameObject(canvas, "ButtonClosePauseSubMenuTutorial");
		TextButtonClosePauseSubMenuTutorial = FindDeepGameObject(canvas, "TextButtonClosePauseSubMenuTutorial");
	}
}