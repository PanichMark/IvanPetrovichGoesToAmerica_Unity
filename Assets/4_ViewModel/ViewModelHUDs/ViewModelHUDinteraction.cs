using UnityEngine;

public class ViewModelHUDinteraction : ViewModelAbstract
{
	public GameObject TextInteractionMessageMain;
	public GameObject TextInteractionMessageFail;
	public GameObject[] TextsGainedItems;
	public GameObject[] ImagesGainedItems;
	public GameObject TextPhraseLine;
	public GameObject HUDinteraction;
	public GameObject HUDphraseLine;

	public GameObject DotInteraction;

	public GameObject TextStrangleHintNPC;

	public ViewModelHUDinteraction(GameObject canvas)
	{
		DotInteraction = FindDeepGameObject(canvas, "DotInteraction");

		TextInteractionMessageMain = FindDeepGameObject(canvas, "TextMainInteraction");
		TextInteractionMessageFail = FindDeepGameObject(canvas, "TextFailInteraction");

		TextsGainedItems = new GameObject[]
		{
			FindDeepGameObject(canvas,"TextGainedItem1"),
			FindDeepGameObject(canvas,"TextGainedItem2"),
			FindDeepGameObject(canvas,"TextGainedItem3")
		};

		ImagesGainedItems = new GameObject[]
		{
			FindDeepGameObject(canvas,"ImageGainedItem1"),
			FindDeepGameObject(canvas,"ImageGainedItem2"),
			FindDeepGameObject(canvas,"ImageGainedItem3")
		};
		TextPhraseLine = FindDeepGameObject(canvas, "TextPhrase");

		HUDinteraction= FindDeepGameObject(canvas, "HUDinteraction");
		HUDphraseLine = FindDeepGameObject(canvas, "HUDphraseLine");

		TextStrangleHintNPC = FindDeepGameObject(canvas, "TextChokeNPC");
	}
}
