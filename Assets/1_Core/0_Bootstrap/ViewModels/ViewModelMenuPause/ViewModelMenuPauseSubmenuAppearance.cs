using UnityEngine;
using UnityEngine.UI;

public class ViewModelMenuPauseSubmenuAppearance
{
	public GameObject ButtonClosePauseSubMenuAppearance;

	public ViewModelMenuPauseSubmenuAppearance(Bootstrap bootstrap, GameObject canvas)
	{
		ButtonClosePauseSubMenuAppearance = bootstrap.FindDeepGameObject(canvas, "ButtonClosePauseSubMenuAppearance");
	}
}