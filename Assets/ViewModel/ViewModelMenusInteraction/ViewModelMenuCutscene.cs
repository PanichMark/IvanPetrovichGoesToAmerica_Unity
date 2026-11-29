using UnityEngine;

public class ViewModelMenuCutscene : ViewModelAbstract
{
	public GameObject TextCutsceneDialogue;

	public GameObject BlackLineUp;
	public GameObject BlackLineDown;

	public GameObject TextSkipCutscene;
	public GameObject CircleSkipCutscene;

	public ViewModelMenuCutscene(GameObject canvas)
	{
		TextCutsceneDialogue = FindDeepGameObject(canvas, "TextCutsceneDialogue");

		BlackLineUp = FindDeepGameObject(canvas, "BlackLineUp");
		BlackLineDown = FindDeepGameObject(canvas, "BlackLineDown");

		TextSkipCutscene = FindDeepGameObject(canvas, "TextSkipCutscene");
		CircleSkipCutscene = FindDeepGameObject(canvas, "CircleSkipCutscene");
	}
}