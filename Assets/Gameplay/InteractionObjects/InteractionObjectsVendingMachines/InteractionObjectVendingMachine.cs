using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class InteractionObjectVendingMachine : GameplayObjectJsonSaveLoad, IInteractable, IElectroShockable
{
	public delegate void OutOfServiceHandler();
	public event OutOfServiceHandler OnWentOutOfService;

	public delegate void InteractionDelegate();
	protected List<GameObject> _spawnedGoods = new List<GameObject>();
	[Header("Object Info")]
	[SerializeField] private string _vendingMachineName;
	[SerializeField] protected GameObject _goodsSpawnPoint;
	[SerializeField] private PlayerMoneyTypes _moneyType;

	[Header("Goods Info")]
	[SerializeField] protected GameObject _goodsForSale;
	[SerializeField] protected int _goodsPrice;
	protected string _goodsName;
	protected float _vendingMachineElectroHealth;
	public bool IsOutOfService { get; protected set; }
	private InteractionObjectLootAbstract _goodsComponent;

	protected string _moneyUI;
	public event IInteractable.InteractableObjectHandler OnInteract;
	protected PlayerMoneyController _playerResourcesMoneyManager;
	protected bool _isAdditionalInteractionHintActive;
	protected LocalizationManager _localizationManager;
	protected string _buyFor;

	protected string _interactionHintMessageFail;
	
	public virtual string InteractionHintMessageMain => $"{InteractionHintMessageAction} {_goodsName} {_goodsPrice} {_buyFor} {_moneyUI}?";
	public virtual string InteractionHintMessageFail => _interactionHintMessageFail;
	public virtual string InteractionHintMessageAction => _localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Action_Purchase", gameObject.name);
	public string InteractionObjectNameSystem => _vendingMachineName;
	public virtual bool IsInteractionHintMessageFailActive => _isAdditionalInteractionHintActive;

	public virtual string InteractionObjectNameUI => _localizationManager.GetLocalizedString(InteractionObjectNameSystem, gameObject.name);

	protected override void InitializeGameplayObjectJsonSaveLoad()
	{
		_localizationManager = ServiceLocator.Resolve<LocalizationManager>();
		SetpUpVendingMachine();

		
		_goodsComponent = _goodsForSale.GetComponent<InteractionObjectLootAbstract>();
		_goodsName = _localizationManager.GetLocalizedString(_goodsComponent.InteractionObjectNameSystem, gameObject.name);
		

		_playerResourcesMoneyManager = ServiceLocator.Resolve<PlayerMoneyController>();
		
		_buyFor = _localizationManager.GetLocalizedString("InteractionObject_VendingMachine_BuyFor", gameObject.name);
		_moneyUI = _localizationManager.GetLocalizedString($"Money_{_moneyType}", gameObject.name);

		_localizationManager.OnLanguageChanged += ChangeLangauge;
	}


	public virtual void SetpUpVendingMachine()
	{

	}

	public void ChangeLangauge(LocalizationManager localizationManager)
	{
		_localizationManager = localizationManager;

		
		_goodsName = _localizationManager.GetLocalizedString(_goodsComponent.InteractionObjectNameSystem, gameObject.name);
		
		
		_moneyUI = _localizationManager.GetLocalizedString($"Money_{_moneyType}", gameObject.name);
		_buyFor = _localizationManager.GetLocalizedString("InteractionObject_VendingMachine_BuyFor", gameObject.name);
	}
	protected void InvokeOnWentOutOfService()
	{
		OnWentOutOfService?.Invoke();
	}

	private void OnDestroy()
	{
		_localizationManager.OnLanguageChanged -= ChangeLangauge;
	}

	public virtual void Interact()
	{
		if (!IsOutOfService)
		{
			if (_playerResourcesMoneyManager.PlayerMoneyRubles >= _goodsPrice)
			{
				_spawnedGoods.RemoveAll(item => item == null || !item.activeInHierarchy);

				if (_spawnedGoods.Count >= 5)
				{
					//Debug.Log(_spawnedGoods.Count);
					Debug.Log("Нельзя купить больше");
					_isAdditionalInteractionHintActive = true;
					_interactionHintMessageFail = $"{_localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Fail_PickUpBoughtGoods", gameObject.name)}!";
					return;
				}

				SpawnGoods(false);

				Debug.Log($"Вы купили {_goodsName}");

				_playerResourcesMoneyManager.DeductMoney(-_goodsPrice);
				_isAdditionalInteractionHintActive = false;

				//Debug.Log(_spawnedGoods.Count);
			}
			else
			{
				Debug.Log("Недостаточно денег");

				_isAdditionalInteractionHintActive = true;
				_interactionHintMessageFail = $"{_localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Fail_NotEnoughMoney", gameObject.name)}!";
			}
		}
		else
		{
			Debug.Log("Out of service");
			_isAdditionalInteractionHintActive = true;
			_interactionHintMessageFail = $"{_localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Fail_OutOfService", gameObject.name)}!";
		}
	}

	protected virtual void SpawnGoods(bool spawnsByBreakingDown)
	{
		if (spawnsByBreakingDown == false)
		{
			OnInteract?.Invoke();
		}

		Vector3 spawnPosition = _goodsSpawnPoint.transform.position;
		Quaternion spawnRotation = _goodsSpawnPoint.transform.rotation;

		GameObject instantiatedObject = Instantiate(_goodsForSale, spawnPosition, spawnRotation);

		InteractionObjectLootAbstract spawnedGoodComponent = instantiatedObject.GetComponent<InteractionObjectLootAbstract>();
		spawnedGoodComponent.SetLootObjectAsVendingMachineGood();

		SceneManager.MoveGameObjectToScene(instantiatedObject, SceneManager.GetSceneAt(1));

		Rigidbody rb = instantiatedObject.AddComponent<Rigidbody>();
		rb.isKinematic = false;
		rb.useGravity = true;

		if (_spawnedGoods.Count >= 1)
		{
			GameObject firstGood = _spawnedGoods[0];
			if (firstGood != null)
			{
				Rigidbody firstRb = firstGood.GetComponent<Rigidbody>();
				if (firstRb != null)
				{
					Vector3 direction = (firstGood.transform.position - instantiatedObject.transform.position).normalized;
					firstRb.AddForce(direction * 2f, ForceMode.Impulse);
				}
			}
		}

		_spawnedGoods.Add(instantiatedObject);
	}

	public void InteractAfterDialogueOrCutscene()
	{
		Interact();
	}

	public virtual void Electrify(float damage)
	{
		if (!IsOutOfService)
		{
			_vendingMachineElectroHealth -= damage;

			if (_vendingMachineElectroHealth <= 0)
			{
				IsOutOfService = true;

				InvokeOnWentOutOfService();

				StartCoroutine(BreakDownAndSpawnGoods());
			}
		}
	}

	protected IEnumerator BreakDownAndSpawnGoods()
	{
		for (int i = 0; i < 5; i++)
		{
			SpawnGoods(true);
			yield return new WaitForSeconds(0.15f);
		}
	}

	public override IEnumerator SaveJsonData(JsonSavefile data)
	{
		if (!System.Enum.TryParse(SceneManager.GetSceneAt(1).name, out GameScenesGameplayEnum currentScene)) yield break;

		if (data.VendingMachinesData == null)
		{
			data.VendingMachinesData = new Dictionary<GameScenesGameplayEnum, List<VendingMachineData>>();
		}
		if (!data.VendingMachinesData.ContainsKey(currentScene))
		{
			data.VendingMachinesData[currentScene] = new List<VendingMachineData>();
		}

		var targetList = data.VendingMachinesData[currentScene];
		int indexInList = targetList.FindIndex(item => item.VendingMachineIndex == GameplayObjectIndex);

		var updatedItem = new VendingMachineData
		{
			VendingMachineIndex = GameplayObjectIndex,
			VendingMachineNameSystem = _vendingMachineName,
			VendingMachineHealth = _vendingMachineElectroHealth,
			VendingMachineSpawnedGoods = _spawnedGoods.Count
		};

		if (indexInList != -1)
		{
			targetList[indexInList] = updatedItem;
		}
		else
		{
			targetList.Add(updatedItem);
		}

		yield return null;
	}

	public override IEnumerator LoadJsonData(JsonSavefile data)
	{
		if (!System.Enum.TryParse(SceneManager.GetSceneAt(1).name, out GameScenesGameplayEnum currentScene)) yield break;

		if (data.VendingMachinesData == null || !data.VendingMachinesData.TryGetValue(currentScene, out var sourceList)) yield break;

		if (sourceList.Count > 0)
		{
			VendingMachineData savedState = sourceList.Find(item => item.VendingMachineIndex == GameplayObjectIndex);

			if (savedState.VendingMachineIndex != 0)
			{
				_vendingMachineElectroHealth = savedState.VendingMachineHealth;

				if (savedState.VendingMachineSpawnedGoods > 0)
				{
					for (int i = 0; i < savedState.VendingMachineSpawnedGoods; i++)
					{
						SpawnGoods(true);
					}
				}

				if (_vendingMachineElectroHealth <= 0)
				{
					IsOutOfService = true;
				}
			}
		}

		yield return null;
	}
}