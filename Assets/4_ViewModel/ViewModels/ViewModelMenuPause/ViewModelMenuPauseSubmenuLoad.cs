using UnityEngine;

public class ViewModelMenuPauseSubmenuLoad : ViewModelAbstract
{
	public GameObject TextPauseSubMenuLoad;

	public GameObject[] ButtonsLoadGameFile;
	public GameObject[] TextGameFileMissionName;
	public GameObject[] TextGameFileSceneName;
	public GameObject[] TextGameFileDateAndTime;
	public GameObject[] ImageSceneGameFile;
	public GameObject[] TextGameFileSlotNumber;

	public GameObject ButtonClosePauseSubMenuLoad;
	public GameObject TextButtonClosePauseSubMenuLoad;

	public GameObject Scrollbar;
	public GameObject ScrollbarHandle;

	public ViewModelMenuPauseSubmenuLoad(GameObject canvas, int numberOfSafeFileSlots)
	{
		ButtonsLoadGameFile = new GameObject[numberOfSafeFileSlots];
		TextGameFileMissionName = new GameObject[numberOfSafeFileSlots];
		TextGameFileSceneName = new GameObject[numberOfSafeFileSlots];
		TextGameFileDateAndTime = new GameObject[numberOfSafeFileSlots];
		ImageSceneGameFile = new GameObject[numberOfSafeFileSlots];

		TextGameFileSlotNumber = new GameObject[numberOfSafeFileSlots];

		TextPauseSubMenuLoad = FindDeepGameObject(canvas, "TextPauseSubMenuLoad");

		for (int i = 0; i < numberOfSafeFileSlots; i++)
		{
			string slotRootName = "ButtonLoadGameFile" + (i + 1);

			ButtonsLoadGameFile[i] = FindDeepGameObject(canvas, $"{slotRootName}");
			//Debug.Log(ButtonsLoadGameFile[i]);
			TextGameFileMissionName[i] = FindDeepGameObject(ButtonsLoadGameFile[i], "TextMissionName");
			TextGameFileSceneName[i] = FindDeepGameObject(ButtonsLoadGameFile[i], "TextSceneName");
			TextGameFileDateAndTime[i] = FindDeepGameObject(ButtonsLoadGameFile[i], "TextDateAndTime");
			ImageSceneGameFile[i] = FindDeepGameObject(ButtonsLoadGameFile[i], "ImageSceneGameFile");
			TextGameFileSlotNumber[i] = FindDeepGameObject(ButtonsLoadGameFile[i], "TextSlotNumber");
		}

		ButtonClosePauseSubMenuLoad = FindDeepGameObject(canvas, "ButtonClosePauseSubMenuLoad");
		TextButtonClosePauseSubMenuLoad = FindDeepGameObject(canvas, "TextButtonClosePauseSubMenuLoad");

		Scrollbar = FindDeepGameObject(canvas, "Scrollbar");
		ScrollbarHandle = FindDeepGameObject(canvas, "ScrollbarHandle");
	}
}