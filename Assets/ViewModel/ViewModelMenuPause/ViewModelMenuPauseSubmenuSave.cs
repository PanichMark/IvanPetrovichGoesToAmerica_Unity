using UnityEngine;

public class ViewModelMenuPauseSubmenuSave : ViewModelAbstract
{
	public GameObject TextPauseSubMenuSave;

	public GameObject ButtonBoxCreateNewGameFile;
	public GameObject ButtonCreateNewGameFile;
	public GameObject TextButtonCreateNewGameFile;

	public GameObject[] ContainersSaveGameFile;

	public GameObject[] ButtonsRewriteGameFile;
	public GameObject[] TextGameFileMissionName;
	public GameObject[] TextGameFileSceneName;
	public GameObject[] TextGameFileDateAndTime;
	public GameObject[] ImageSceneGameFile;

	public GameObject[] TextGameFileSlotNumber;

	public GameObject[] ButtonsDeleteGameFile;
	public GameObject[] TextButtonsDeleteGameFile;

	public GameObject ButtonClosePauseSubMenuSave;
	public GameObject TextButtonClosePauseSubMenuSave;

	public GameObject Scrollbar;
	public GameObject ScrollbarHandle;

	public ViewModelMenuPauseSubmenuSave(GameObject canvas, int numberOfSafeFileSlots)
	{
		ContainersSaveGameFile = new GameObject[numberOfSafeFileSlots];

		ButtonsRewriteGameFile = new GameObject[numberOfSafeFileSlots];
		TextGameFileSceneName = new GameObject[numberOfSafeFileSlots];
		TextGameFileDateAndTime = new GameObject[numberOfSafeFileSlots];
		TextGameFileMissionName = new GameObject[numberOfSafeFileSlots];
		ImageSceneGameFile = new GameObject[numberOfSafeFileSlots];

		TextGameFileSlotNumber = new GameObject[numberOfSafeFileSlots];

		ButtonsDeleteGameFile = new GameObject[numberOfSafeFileSlots];
		TextButtonsDeleteGameFile = new GameObject[numberOfSafeFileSlots];

		TextPauseSubMenuSave = FindDeepGameObject(canvas, "TextPauseSubMenuSave");

		ButtonBoxCreateNewGameFile = FindDeepGameObject(canvas, "ButtonBoxCreateNewGameFile");
		ButtonCreateNewGameFile = FindDeepGameObject(canvas, "ButtonCreateNewGameFile");
		TextButtonCreateNewGameFile = FindDeepGameObject(canvas, "TextCreateNewGameFile");

		string textMissionNameGameFile = "TextMissionName";
		string textSceneNameGameFile = "TextSceneName";
		string textDateAndTimeGameFile = "TextDateAndTime";
		string imageSceneGameFile = "ImageSceneGameFile";

		string textButtonDeleteGameFileName = "TextButtonDeleteGameFile";

		for (int i = 0; i < numberOfSafeFileSlots; i++)
		{
			string containerSaveGameFile = "ButtonSave" + (i + 1);

			string buttonRewriteGameFile = "ButtonSaveGameFile" + (i + 1);
			string buttonDeleteGameFileName = "ButtonDeleteGameFile" + (i + 1);

			ContainersSaveGameFile[i] = FindDeepGameObject(canvas, containerSaveGameFile);

			ButtonsRewriteGameFile[i] = FindDeepGameObject(canvas, buttonRewriteGameFile);
			TextGameFileSceneName[i] = FindDeepGameObject(ButtonsRewriteGameFile[i], textSceneNameGameFile);
			TextGameFileDateAndTime[i] = FindDeepGameObject(ButtonsRewriteGameFile[i], textDateAndTimeGameFile);
			TextGameFileMissionName[i] = FindDeepGameObject(ButtonsRewriteGameFile[i], textMissionNameGameFile);
			ImageSceneGameFile[i] = FindDeepGameObject(ButtonsRewriteGameFile[i], imageSceneGameFile);

			ButtonsDeleteGameFile[i] = FindDeepGameObject(canvas, buttonDeleteGameFileName);
			TextButtonsDeleteGameFile[i] = FindDeepGameObject(ButtonsDeleteGameFile[i], textButtonDeleteGameFileName);

			TextGameFileSlotNumber[i] = FindDeepGameObject(ButtonsRewriteGameFile[i], "TextSlotNumber");
		}

		ButtonClosePauseSubMenuSave = FindDeepGameObject(canvas, "ButtonClosePauseSubMenuSave");
		TextButtonClosePauseSubMenuSave = FindDeepGameObject(canvas, "TextButtonClosePauseSubMenuSave");

		Scrollbar = FindDeepGameObject(canvas, "Scrollbar");
		ScrollbarHandle = FindDeepGameObject(canvas, "ScrollbarHandle");
	}
}