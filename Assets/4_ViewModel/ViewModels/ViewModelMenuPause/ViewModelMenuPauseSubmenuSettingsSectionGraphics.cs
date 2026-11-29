using UnityEngine;

public class ViewModelMenuPauseSubmenuSettingsSectionGraphics : ViewModelAbstract
{
	public GameObject TextSectionGraphicsMessage;

	public GameObject ToggleTurnOnShadows;
	public GameObject TextToggleTurnOnShadows;
	public GameObject ToggleTurnOnSSAO;
	public GameObject TextToggleTurnOnSSAO;

	public ViewModelMenuPauseSubmenuSettingsSectionGraphics(GameObject canvas)
	{
		TextSectionGraphicsMessage = FindDeepGameObject(canvas, "TextSectionGraphicsMessage");

		ToggleTurnOnShadows = FindDeepGameObject(canvas, "ToggleTurnOnShadows");
		TextToggleTurnOnShadows = FindDeepGameObject(canvas, "TextToggleTurnOnShadows");
		ToggleTurnOnSSAO = FindDeepGameObject(canvas, "ToggleTurnOnSSAO");
		TextToggleTurnOnSSAO = FindDeepGameObject(canvas, "TextToggleTurnOnSSAO");
	}
}
