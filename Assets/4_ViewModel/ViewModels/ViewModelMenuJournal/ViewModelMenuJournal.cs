using UnityEngine;

public class ViewModelMenuJournal : ViewModelAbstract
{
	public GameObject ButtonCloseJournalMenu;
	public GameObject TextButtonCloseJournalMenu;

	public GameObject JournalSectionMissionInfo;
	public GameObject ButtonJournalSectionMissionInfo;
	public GameObject TextButtonJournalSectionMissionInfo;

	public GameObject JournalSectionSkillTree;
	public GameObject ButtonJournalSectionSkillTree;
	public GameObject TextButtonJournalSectionSkillTree;

	public GameObject JournalSectionInventory;
	public GameObject ButtonJournalSectionInventory;
	public GameObject TextButtonJournalSectionInventory;

	public GameObject JournalSectionStatistics;
	public GameObject ButtonJournalSectionStatistics;
	public GameObject TextButtonJournalSectionStatistics;

	public ViewModelMenuJournal(GameObject canvas)
	{
		ButtonCloseJournalMenu = FindDeepGameObject(canvas, "ButtonCloseJournalMenu");
		TextButtonCloseJournalMenu = FindDeepGameObject(canvas, "TextButtonCloseJournalMenu");

		JournalSectionMissionInfo = FindDeepGameObject(canvas, "JournalSubSectionMissionInfo");
		ButtonJournalSectionMissionInfo = FindDeepGameObject(canvas, "ButtonJournalSubSectionMissionInfo");
		TextButtonJournalSectionMissionInfo = FindDeepGameObject(canvas, "TextButtonJournalSubSectionMissionInfo");

		JournalSectionSkillTree = FindDeepGameObject(canvas, "JournalSubSectionMissionSkillTree");
		ButtonJournalSectionSkillTree = FindDeepGameObject(canvas, "ButtonJournalSubSectionMissionSkillTree");
		TextButtonJournalSectionSkillTree = FindDeepGameObject(canvas, "TextButtonJournalSubSectionMissionSkillTree");

		JournalSectionInventory = FindDeepGameObject(canvas, "JournalSubSectionMissionInventory");
		ButtonJournalSectionInventory = FindDeepGameObject(canvas, "ButtonJournalSubSectionMissionInventory");
		TextButtonJournalSectionInventory = FindDeepGameObject(canvas, "TextButtonJournalSubSectionMissionInventory");

		JournalSectionStatistics = FindDeepGameObject(canvas, "JournalSubSectionMissionStatistics");
		ButtonJournalSectionStatistics = FindDeepGameObject(canvas, "ButtonJournalSubSectionMissionStatistics");
		TextButtonJournalSectionStatistics = FindDeepGameObject(canvas, "TextButtonJournalSubSectionMissionStatistics");
	}
}