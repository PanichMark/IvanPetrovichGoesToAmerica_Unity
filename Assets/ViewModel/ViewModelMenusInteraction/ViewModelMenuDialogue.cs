using UnityEngine;

public class ViewModelMenuDialogue : ViewModelAbstract
{
	public GameObject TextDialogueLine;
	public GameObject ButtonDialogueYes;
	public GameObject ButtonDialogueNo;
	public GameObject TextDialogueYes;
	public GameObject TextDialogueNo;

	public ViewModelMenuDialogue(GameObject canvas)
	{
		
		TextDialogueLine = FindDeepGameObject(canvas, "TextDialogue");
		
		ButtonDialogueYes = FindDeepGameObject(canvas, "ButtonDialogueYes");
		ButtonDialogueNo = FindDeepGameObject(canvas, "ButtonDialogueNo");
		TextDialogueYes = FindDeepGameObject(canvas, "TextDialogueYes");
		TextDialogueNo = FindDeepGameObject(canvas, "TextDialogueNo");
	}
}