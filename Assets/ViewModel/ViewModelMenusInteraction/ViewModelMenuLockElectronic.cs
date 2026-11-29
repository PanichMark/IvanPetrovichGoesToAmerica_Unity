using UnityEngine;

public class ViewModelMenuLockElectronic : ViewModelAbstract
{
	public GameObject[] ButtonsLockElectronic;
	public GameObject ButtonCloseMenuLockpickElectronic;
	public GameObject TextButtonCloseMenuLockpickElectronic;

	public ViewModelMenuLockElectronic(GameObject canvas)
	{
		ButtonsLockElectronic = new GameObject[]
		{
			FindDeepGameObject(canvas, "ButtonLockElectronic1"),
			FindDeepGameObject(canvas, "ButtonLockElectronic2"),
			FindDeepGameObject(canvas, "ButtonLockElectronic3"),
			FindDeepGameObject(canvas, "ButtonLockElectronic4"),
			FindDeepGameObject(canvas, "ButtonLockElectronic5"),
			FindDeepGameObject(canvas, "ButtonLockElectronic6"),
			FindDeepGameObject(canvas, "ButtonLockElectronic7"),
			FindDeepGameObject(canvas, "ButtonLockElectronic8"),
			FindDeepGameObject(canvas, "ButtonLockElectronic9")
		};
		ButtonCloseMenuLockpickElectronic = FindDeepGameObject(canvas, "ButtonExitLockpickElectronicMenu");
		TextButtonCloseMenuLockpickElectronic = FindDeepGameObject(canvas, "TextButtonExitLockpickElectronicMenu");
	}
}