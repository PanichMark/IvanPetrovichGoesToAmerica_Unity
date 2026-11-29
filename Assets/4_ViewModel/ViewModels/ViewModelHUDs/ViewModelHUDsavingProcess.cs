using UnityEngine;

public class ViewModelHUDsavingProcess : ViewModelAbstract
{
	public GameObject Gear;

	public ViewModelHUDsavingProcess(GameObject canvas)
	{
		Gear = FindDeepGameObject(canvas, "Gear");
	}
}
