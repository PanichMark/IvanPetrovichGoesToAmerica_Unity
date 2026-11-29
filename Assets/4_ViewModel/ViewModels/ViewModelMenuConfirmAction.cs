using UnityEngine;

public class ViewModelMenuConfirmAction : ViewModelAbstract
{
	public GameObject TextActionMessage;

	public GameObject ButtonConfirmAction;
	public GameObject TextButtonConfirmAction;

	public GameObject ButtonCancelAction;
	public GameObject TextButtonCancelAction;


	public ViewModelMenuConfirmAction(GameObject canvas)
	{
		TextActionMessage = FindDeepGameObject(canvas, "TextActionMessage");

		ButtonConfirmAction = FindDeepGameObject(canvas, "ButtonConfirmAction");
		TextButtonConfirmAction = FindDeepGameObject(canvas, "TextButtonConfirmAction");

		ButtonCancelAction = FindDeepGameObject(canvas, "ButtonCancelAction");
		TextButtonCancelAction = FindDeepGameObject(canvas, "TextButtonCancelAction");
	}
}
