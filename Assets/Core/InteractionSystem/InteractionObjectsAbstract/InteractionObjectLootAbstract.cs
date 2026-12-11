using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public abstract class InteractionObjectLootAbstract : GameplayObjectJsonSaveLoad, IInteractable
{
	public event IInteractable.InteractableObjectHandler OnInteract;
	[SerializeField] protected string _interactionObjectNameSystem;
	private PlayerInteractionController _playerInteractionController;
	protected Collider _collider;
	protected bool _isItVendingMachineGood;
	public	void SetLootObjectAsVendingMachineGood()
	{
		_isItVendingMachineGood = true;
	}

	public override void AssignGameplayObjectIndex(int index)
	{
		if (!_isItVendingMachineGood)
		{
			GameplayObjectIndex = index;
		}
		else
		{
			//Vending Machine good is not saved on its own, its being spawned by vending machine on its LoadData
		}
	}

	public virtual string InteractionObjectNameSystem => _interactionObjectNameSystem;

	protected abstract bool _shouldShowGainedItem { get; }


	public GameObject GameObjectPlayer { get; protected set; }
	protected LocalizationManager _localizationManager;
	public Collider LootObjectCollider { get; protected set; }
	public string InteractionHintMessageAction { get; protected set; }

	public bool WasLootItemCollected { get; protected set; }


	public TextMeshProUGUI NameGainedItem => null;

	public virtual Sprite IconGainedItem => LootObjectIcon;
	public virtual string InteractionObjectNameUI => $"{_localizationManager.GetLocalizedString(_interactionObjectNameSystem, gameObject.name)}";

	public virtual Sprite LootObjectIcon { get; protected set; }

	public virtual string InteractionHintMessageMain => $"{InteractionHintMessageAction} {InteractionObjectNameUI}?";
	public virtual string InteractionHintMessageFail => $"{_localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Fail_CannotPickUpMore", gameObject.name)} {InteractionObjectNameUI}!";
	public virtual bool IsInteractionHintMessageFailActive => false;

	protected override void InitializeGameplayObjectJsonSaveLoad()
	{
		_playerInteractionController = ServiceLocator.Resolve<PlayerInteractionController>();
		_localizationManager = ServiceLocator.Resolve<LocalizationManager>();
		LootObjectCollider = GetComponent<Collider>();
		GameObjectPlayer = ServiceLocator.Resolve(ServiceLocatorPlayerGameObjectsEnum.Player);
		_collider = GetComponent<Collider>();
		InteractionHintMessageAction = _localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Action_Loot", gameObject.name);
		InitializeLootObject();
		_localizationManager.OnLanguageChanged += ChangeLanguage;
	}

	public void SendGainedItemInfoToInteractionController()
	{
		if (_shouldShowGainedItem)
		{
			_playerInteractionController.ShowGainedItems(InteractionObjectNameUI, IconGainedItem);
		}
	}

	protected void SendOnInteractedSignal()
	{
		//Debug.Log("SEND ON INTERACT MESSAGE");
		OnInteract?.Invoke();
	}

	public virtual void Interact()
	{
		Rigidbody rb = GetComponent<Rigidbody>();
		if (rb != null)
		{
			Destroy(rb);
		}

		SendGainedItemInfoToInteractionController();
		LootObjectCollider.enabled = false;
		gameObject.tag = "Untagged";
		StartCoroutine(MoveTowardsPlayer());
		SendOnInteractedSignal();
	}

	public virtual void InteractAfterDialogueOrCutscene()
	{
		Debug.Log("DIALOGUE INTERACT!");
		SendGainedItemInfoToInteractionController();
		gameObject.SetActive(false);
		SendOnInteractedSignal();
	}

	public virtual void ChangeLanguage(LocalizationManager localizationManager)
	{
		_localizationManager = localizationManager;
		InteractionHintMessageAction = _localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Action_Loot", gameObject.name);
	}

	protected virtual void InitializeLootObject()
	{

	}

	private IEnumerator MoveTowardsPlayer()
	{
		float currentSpeed = 3.5f; 
		float speedIncrease = 5;

		while (true)
		{
			Vector3 targetPosition = GameObjectPlayer.transform.position + Vector3.up * 1f;
			transform.position = Vector3.MoveTowards(transform.position, targetPosition, currentSpeed * Time.deltaTime);

			if ((transform.position - targetPosition).sqrMagnitude < 0.001f)
			{
				SetLootTurnOffAfterLooted();
				break;
			}

			currentSpeed += speedIncrease * Time.deltaTime;
			yield return null;
		}

		WasLootItemCollected = true;

		OnAfterLooted();
	}

	protected virtual void SetLootTurnOffAfterLooted()
	{
		gameObject.SetActive(false);
	}

	protected virtual void OnAfterLooted()
	{

	}

	public void MakeLootObjectNPC()
	{
		gameObject.tag = "Untagged";
		LootObjectCollider.enabled = false;
	}

	private void OnDestroy()
	{
		_localizationManager.OnLanguageChanged -= ChangeLanguage;
	}

	public override IEnumerator SaveJsonData(JsonSavefile data)
	{
		if (!_isItVendingMachineGood)
		{
			if (!System.Enum.TryParse(SceneManager.GetSceneAt(1).name, out GameScenesGameplayEnum currentScene)) yield break;

			if (data.LootObjectsData == null)
			{
				data.LootObjectsData = new Dictionary<GameScenesGameplayEnum, List<LootObjectData>>();
			}
			if (!data.LootObjectsData.ContainsKey(currentScene))
			{
				data.LootObjectsData[currentScene] = new List<LootObjectData>();
			}

			var targetList = data.LootObjectsData[currentScene];
			int indexInList = targetList.FindIndex(item => item.LootObjectIndex == GameplayObjectIndex);

			var updatedItem = new LootObjectData
			{
				LootObjectIndex = GameplayObjectIndex,
				LootObjectNameSystem = InteractionObjectNameSystem,
				IsLootObjectCollected = WasLootItemCollected
			};

			if (indexInList != -1)
			{
				targetList[indexInList] = updatedItem;
			}
			else
			{
				targetList.Add(updatedItem);
			}
		}

		yield return null;
	}

	public override IEnumerator LoadJsonData(JsonSavefile data)
	{
		if (!_isItVendingMachineGood)
		{
			if (!System.Enum.TryParse(SceneManager.GetSceneAt(1).name, out GameScenesGameplayEnum currentScene)) yield break;

			if (data.LootObjectsData == null || !data.LootObjectsData.TryGetValue(currentScene, out var sourceList)) yield break;

			if (sourceList.Count > 0)
			{
				LootObjectData savedState = sourceList.Find(item => item.LootObjectIndex == GameplayObjectIndex);

				//Debug.Log($"{savedState.LootObjectNameSystem} {gameObject.name}");
				//Debug.Log(savedState.IsLootObjectCollected);

				if (savedState.LootObjectIndex != 0 && savedState.IsLootObjectCollected)
				{
					WasLootItemCollected = true;
					gameObject.SetActive(false);
				}

				
			}
		}

		yield return null;
	}
}