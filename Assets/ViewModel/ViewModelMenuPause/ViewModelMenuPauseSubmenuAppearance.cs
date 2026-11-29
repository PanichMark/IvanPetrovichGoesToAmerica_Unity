using UnityEngine;
using UnityEngine.UI;

public class ViewModelMenuPauseSubmenuAppearance : ViewModelAbstract
{
	public GameObject ButtonClosePauseSubMenuAppearance;

	public ViewModelMenuPauseSubmenuAppearance(GameObject canvas)
	{
		ButtonClosePauseSubMenuAppearance = FindDeepGameObject(canvas, "ButtonClosePauseSubMenuAppearance");
	}
}