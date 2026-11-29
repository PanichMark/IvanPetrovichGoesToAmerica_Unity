using UnityEngine;

public class ViewModelMenuJournalSectionInventory : ViewModelAbstract
{
	public GameObject TextPlayerMoneyRubles;
	public GameObject TextHealingItems;
	public GameObject TextManaReplenishItems;

	public GameObject[] InventoryRows;
	public GameObject[] ButtonsInventorySlots;
	public GameObject[] ImagesInventorySlotItems;

	public GameObject Scrollbar;
	public GameObject ScrollbarHandle;

	public GameObject TextCurrentInventoryItemName;
	public GameObject ImageCurrentInventoryItem;
	public GameObject TextCurrentInventoryItemDescription;

	public GameObject TextNoItemsFound;
	public GameObject TextChooseItem;

	public GameObject Inventory;

	public ViewModelMenuJournalSectionInventory(GameObject canvas, int numberOfInventoryRows, int numberOfInventorySlots)
	{
		InventoryRows = new GameObject[numberOfInventoryRows];
		ButtonsInventorySlots = new GameObject[numberOfInventoryRows];
		ImagesInventorySlotItems = new GameObject[numberOfInventoryRows];

		TextPlayerMoneyRubles = FindDeepGameObject(canvas, "TextPlayerMoneyRubles");
		TextHealingItems = FindDeepGameObject(canvas, "TextHealingItems");
		TextManaReplenishItems = FindDeepGameObject(canvas, "TextManaReplenishItems");

		Scrollbar = FindDeepGameObject(canvas, "Scrollbar");
		ScrollbarHandle = FindDeepGameObject(canvas, "ScrollbarHandle");

		TextCurrentInventoryItemName = FindDeepGameObject(canvas, "TextCurrentInventoryItemName");
		ImageCurrentInventoryItem = FindDeepGameObject(canvas, "ImageCurrentInventoryItem");
		TextCurrentInventoryItemDescription = FindDeepGameObject(canvas, "TextCurrentInventoryItemDescription");

		for (int i = 0; i < numberOfInventoryRows; i++)
		{
			string inventoryRow = "InventoryRow" + (i + 1);
			InventoryRows[i] = FindDeepGameObject(canvas, inventoryRow);
		}

		for (int i = 0; i < numberOfInventorySlots; i++)
		{
			
			string inventoryItemSlot = "InventoryItemSlot" + (i + 1);
			string inventoryItemSlotImage = "InventoryItemSlotImage" + (i + 1);

			
			ButtonsInventorySlots[i] = FindDeepGameObject(canvas, inventoryItemSlot);
			Debug.Log(ButtonsInventorySlots[i].name);
			ImagesInventorySlotItems[i] = FindDeepGameObject(canvas, inventoryItemSlotImage);
		}

		TextNoItemsFound = FindDeepGameObject(canvas, "TextNoItemsFound");
		TextChooseItem = FindDeepGameObject(canvas, "TextChooseItem");

		Inventory = FindDeepGameObject(canvas, "Inventory");
	}
}
