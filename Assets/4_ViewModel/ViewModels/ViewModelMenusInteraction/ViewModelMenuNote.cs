using UnityEngine;

public class ViewModelMenuNote : ViewModelAbstract
{
	public GameObject TextNote;
	public GameObject ImageNote;
	public GameObject ImageNoteBlackBackground;
	public GameObject ButtonCloseMenuNote;
	public GameObject TextButtonCloseMenuNote;

	public ViewModelMenuNote( GameObject canvas)
	{
		ButtonCloseMenuNote = FindDeepGameObject(canvas, "ButtonExitReadNoteMenu");
		TextButtonCloseMenuNote = FindDeepGameObject(canvas, "TextButtonExitReadNoteMenu");
		ImageNote = FindDeepGameObject(canvas, "ImageNote");
		TextNote = FindDeepGameObject(canvas, "TextNote");
		ImageNoteBlackBackground = FindDeepGameObject(canvas, "ImageNoteBlackBackground");
	}
}