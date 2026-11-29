using UnityEngine;

public class ViewModelHUDsavingProcess : ViewModelAbstract
{
	public GameObject Gear;

	public ViewModelHUDsavingProcess(Bootstrap bootstrap, GameObject canvas)
	{
		Gear = bootstrap.FindDeepGameObject(canvas, "Gear");
	}
}
