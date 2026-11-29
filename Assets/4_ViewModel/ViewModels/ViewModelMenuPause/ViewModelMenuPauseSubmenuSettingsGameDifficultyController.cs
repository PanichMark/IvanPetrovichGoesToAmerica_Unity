using UnityEngine;

public class ViewModelMenuPauseSubmenuSettingsGameDifficultyController : ViewModelAbstract
{
	public GameObject ImageGameDifficulty;
	public GameObject TextGameDifficultyHeader;
	public GameObject TextGameDifficultyDescription;

	public GameObject ButtonNextGameDifficulty;
	public GameObject ButtonPreviousGameDifficulty;

	public GameObject ButtonCloseSettingsGameDifficulty;
	public GameObject TextButtonCloseSettingsGameDifficulty;

	public GameObject DifficultyNotAvailable;
	public GameObject TextDifficultyNotAvailable;

	public ViewModelMenuPauseSubmenuSettingsGameDifficultyController(GameObject canvas)
	{
		ImageGameDifficulty = FindDeepGameObject(canvas, "ImageGameDifficulty");
		TextGameDifficultyHeader = FindDeepGameObject(canvas, "TextGameDifficultyHeader");
		TextGameDifficultyDescription = FindDeepGameObject(canvas, "TextGameDifficultyDescription");

		ButtonNextGameDifficulty = FindDeepGameObject(canvas, "ButtonNextGameDifficulty");
		ButtonPreviousGameDifficulty = FindDeepGameObject(canvas, "ButtonPreviousGameDifficulty");

		ButtonCloseSettingsGameDifficulty = FindDeepGameObject(canvas, "ButtonCloseSettingsGameDifficulty");
		TextButtonCloseSettingsGameDifficulty = FindDeepGameObject(canvas, "TextButtonCloseSettingsGameDifficulty");

		DifficultyNotAvailable = FindDeepGameObject(canvas, "DifficultyNotAvailable");
		TextDifficultyNotAvailable = FindDeepGameObject(canvas, "TextDifficultyNotAvailable");
	}
}