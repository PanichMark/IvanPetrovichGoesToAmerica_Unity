using UnityEngine;

public class ViewModelMenuLockMechanical : ViewModelAbstract
{
	public GameObject ButtonCloseMenuLockpickMechanical;
	public GameObject TextButtonCloseMenuLockpickMechanical;
	public GameObject ButtonMoveLockMechanismUp;
	public GameObject ButtonMoveLockMechanismDown;
	public GameObject ButtonMoveLockMechanismRight;
	public GameObject ButtonMoveLockMechanismLeft;


	public ViewModelMenuLockMechanical(GameObject canvas)
	{
		ButtonCloseMenuLockpickMechanical = FindDeepGameObject(canvas, "ButtonExitLockpickMechanicalMenu");
		TextButtonCloseMenuLockpickMechanical = FindDeepGameObject(canvas, "TextButtonExitLockpickMechanicalMenu");

		ButtonMoveLockMechanismUp = FindDeepGameObject(canvas, "ButtonUp");
		ButtonMoveLockMechanismDown = FindDeepGameObject(canvas, "ButtonDown");
		ButtonMoveLockMechanismRight = FindDeepGameObject(canvas, "ButtonRight");
		ButtonMoveLockMechanismLeft = FindDeepGameObject(canvas, "ButtonLeft");
	}
}