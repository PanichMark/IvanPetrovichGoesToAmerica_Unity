using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InteractionObjectVendingMachineCasino : InteractionObjectVendingMachine
{
	[Header("Casino Prizes")]
	[SerializeField] private List<GameObject> _prize2Same = new List<GameObject>();
	[SerializeField] private List<GameObject> _prize3Same = new List<GameObject>();
	[SerializeField] private List<GameObject> _prizeJackpot = new List<GameObject>();

	[Header("Casino Objects")]
	[SerializeField] private GameObject _slot1;
	[SerializeField] private GameObject _slot2;
	[SerializeField] private GameObject _slot3;

	[SerializeField] private GameObject _handle;
	private const float HandleTiltAngle = 45f;
	private const float HandleTiltDuration = 0.3f;

	private const float _rotationSpeed = 720f;

	private const int SectionAngle = 45;
	private const float InitialSpinDuration = 1f;
	private const float StopDuration = 0.5f;
	private const float PrizeSpawnDelay = 0.1f;
	private const int SectionsPerReel = 8;

	private GameObject[] _slots;
	private Quaternion[] _slotStartRotations;
	private int[] _slotInitialOffsets;
	private bool _isSpinning;
	private int _casinoResult;


	public override string InteractionHintMessageMain => $"{InteractionObjectNameUI} {_buyFor} {_goodsPrice} {_moneyUI}?";
	public override bool IsInteractionHintMessageFailActive => _isAdditionalInteractionHintActive;

	public override void SetpUpVendingMachine()
	{
		_interactionHintMessageFail = string.Empty;
		_slots = new[] {_slot1, _slot2, _slot3};
		_slotStartRotations = new Quaternion[_slots.Length];
		_slotInitialOffsets = new int[_slots.Length];
		SetRandomInitialSlotRotations();
	}

	private void SetRandomInitialSlotRotations()
	{
		for (int i = 0; i < _slots.Length; i++)
		{
			int sectionOffset = Random.Range(0, SectionsPerReel);
			int direction = 1;
			if (Random.Range(0, 2) == 0)
			{
				direction = -1;
			}

			_slotInitialOffsets[i] = direction * sectionOffset * SectionAngle;
			_slots[i].transform.localRotation *= Quaternion.AngleAxis(_slotInitialOffsets[i], Vector3.right);
			_slotStartRotations[i] = _slots[i].transform.localRotation;
		}
	}

	public override void Interact()
	{
		if (!IsOutOfService)
		{
			if (_isSpinning)
			{
				_isAdditionalInteractionHintActive = true;
				_interactionHintMessageFail = $"{_localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Fail_Wait", gameObject.name)}!";
			}
			else
			{
				if (_playerResourcesMoneyManager.PlayerMoneyRubles < _goodsPrice)
				{
					_isAdditionalInteractionHintActive = true;
					_interactionHintMessageFail = $"{_localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Fail_NotEnoughMoney", gameObject.name)}!";
				}
				else
				{
					_isAdditionalInteractionHintActive = false;
					_playerResourcesMoneyManager.DeductMoney(-_goodsPrice);
					StartCoroutine(PlayCasino());
				}
			}
		}
		else
		{
			Debug.Log("Out of service");
			_isAdditionalInteractionHintActive = true;
			_interactionHintMessageFail = $"{_localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Fail_OutOfService", gameObject.name)}!";
		}
	}

	private IEnumerator TiltHandleCoroutine()
	{
		Quaternion rest = _handle.transform.localRotation;
		float elapsed = 0f;
		while (elapsed < HandleTiltDuration)
		{
			elapsed += Time.deltaTime;
			float t = Mathf.Clamp01(elapsed / HandleTiltDuration);
			_handle.transform.localRotation = rest * Quaternion.AngleAxis(Mathf.Lerp(0f, HandleTiltAngle, t), Vector3.right);
			yield return null;
		}
		_handle.transform.localRotation = rest * Quaternion.AngleAxis(HandleTiltAngle, Vector3.right);

		elapsed = 0f;
		while (elapsed < HandleTiltDuration)
		{
			elapsed += Time.deltaTime;
			float t = Mathf.Clamp01(elapsed / HandleTiltDuration);
			_handle.transform.localRotation = rest * Quaternion.AngleAxis(Mathf.Lerp(HandleTiltAngle, 0f, t), Vector3.right);
			yield return null;
		}
		_handle.transform.localRotation = rest;
	}

	public override void Electrify(float damage)
	{
		if (!_isSpinning)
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
	}

	private IEnumerator PlayCasino()
	{
		_isAdditionalInteractionHintActive = true;
		StartCoroutine(TiltHandleCoroutine());
		yield return new WaitForSeconds(HandleTiltDuration);
		_isSpinning = true;
		int[] resultSections = new int[_slots.Length];
		float[] currentAngles = new float[_slots.Length];

		float elapsed = 0f;
		while (elapsed < InitialSpinDuration)
		{
			float deltaTime = Time.deltaTime;
			elapsed += deltaTime;
			RotateSlots(currentAngles, _rotationSpeed * deltaTime);
			yield return null;
		}

		for (int i = 0; i < _slots.Length; i++)
		{
			resultSections[i] = Random.Range(0, SectionsPerReel);
			yield return StopSlot(i, resultSections[i], currentAngles);
			Debug.Log($"Slot {i} stopped on cell {resultSections[i]}");
		}

		// Итог рассчитывается только после завершения остановки третьего барабана.
		_casinoResult = GetResult(resultSections);
		if (_casinoResult == 3)
		{
			Debug.Log("Jackpot");
		}

		StartCoroutine(SpawnPrizeItemsCoroutine());
	}

	private IEnumerator SpawnPrizeItemsCoroutine()
	{
		if (_casinoResult == 1)
		{
			for (int i = 0; i < _prize2Same.Count; i++)
			{
				GameObject spawnedGood = Instantiate(_prize2Same[i], _goodsSpawnPoint.transform.position, _goodsSpawnPoint.transform.rotation);
				InteractionObjectLootAbstract loot = spawnedGood.GetComponent<InteractionObjectLootAbstract>();
				loot.SetLootObjectAsVendingMachineGood();
				SceneManager.MoveGameObjectToScene(spawnedGood, SceneManager.GetSceneAt(1));

				Rigidbody rigidbody = spawnedGood.AddComponent<Rigidbody>();
				rigidbody.isKinematic = false;
				rigidbody.useGravity = true;

				if (i < _prize2Same.Count - 1)
				{
					yield return new WaitForSeconds(PrizeSpawnDelay);
				}
			}
		}
		else if (_casinoResult == 2)
		{
			for (int i = 0; i < _prize3Same.Count; i++)
			{
				GameObject spawnedGood = Instantiate(_prize3Same[i], _goodsSpawnPoint.transform.position, _goodsSpawnPoint.transform.rotation);
				InteractionObjectLootAbstract loot = spawnedGood.GetComponent<InteractionObjectLootAbstract>();
				loot.SetLootObjectAsVendingMachineGood();
				SceneManager.MoveGameObjectToScene(spawnedGood, SceneManager.GetSceneAt(1));

				Rigidbody rigidbody = spawnedGood.AddComponent<Rigidbody>();
				rigidbody.isKinematic = false;
				rigidbody.useGravity = true;

				if (i < _prize3Same.Count - 1)
				{
					yield return new WaitForSeconds(PrizeSpawnDelay);
				}
			}
		}
		else if (_casinoResult == 3)
		{
			for (int i = 0; i < _prizeJackpot.Count; i++)
			{
				GameObject spawnedGood = Instantiate(_prizeJackpot[i], _goodsSpawnPoint.transform.position, _goodsSpawnPoint.transform.rotation);
				InteractionObjectLootAbstract loot = spawnedGood.GetComponent<InteractionObjectLootAbstract>();
				loot.SetLootObjectAsVendingMachineGood();
				SceneManager.MoveGameObjectToScene(spawnedGood, SceneManager.GetSceneAt(1));

				Rigidbody rigidbody = spawnedGood.AddComponent<Rigidbody>();
				rigidbody.isKinematic = false;
				rigidbody.useGravity = true;

				if (i < _prizeJackpot.Count - 1)
				{
					yield return new WaitForSeconds(PrizeSpawnDelay);
				}
			}
		}

		_interactionHintMessageFail = string.Empty;
		_isSpinning = false;
		_isAdditionalInteractionHintActive = false;
	}



	private void RotateSlots(float[] currentAngles, float deltaAngle)
	{
		for (int i = 0; i < _slots.Length; i++)
		{
			currentAngles[i] += deltaAngle;
			_slots[i].transform.localRotation = _slotStartRotations[i] * Quaternion.AngleAxis(currentAngles[i], Vector3.right);
		}
	}

	private IEnumerator StopSlot(int slotIndex, int resultSection, float[] currentAngles)
	{
		float targetAngle = resultSection * SectionAngle - _slotInitialOffsets[slotIndex];
		float remainingAngle = Mathf.Repeat(targetAngle - currentAngles[slotIndex], 360f);
		if (remainingAngle < SectionAngle)
		{
			remainingAngle += 360f;
		}

		float startAngle = currentAngles[slotIndex];
		float endAngle = startAngle + remainingAngle;
		float elapsed = 0f;

		while (elapsed < StopDuration)
		{
			float deltaTime = Time.deltaTime;
			elapsed += deltaTime;
			float progress = Mathf.Clamp01(elapsed / StopDuration);
			float easedProgress = 1f - Mathf.Pow(1f - progress, 3f);
			currentAngles[slotIndex] = Mathf.Lerp(startAngle, endAngle, easedProgress);
			_slots[slotIndex].transform.localRotation = _slotStartRotations[slotIndex] * Quaternion.AngleAxis(currentAngles[slotIndex], Vector3.right);

			for (int i = 0; i < _slots.Length; i++)
			{
				if (i > slotIndex)
				{
					currentAngles[i] += _rotationSpeed * deltaTime;
					_slots[i].transform.localRotation = _slotStartRotations[i] * Quaternion.AngleAxis(currentAngles[i], Vector3.right);
				}
			}

			yield return null;
		}

		currentAngles[slotIndex] = endAngle;
		_slots[slotIndex].transform.localRotation = _slotStartRotations[slotIndex] * Quaternion.AngleAxis(endAngle, Vector3.right);
	}

	private int GetResult(int[] sections)
	{
		if (sections[0] == 0 && sections[1] == 0 && sections[2] == 0)
		{
			return 3; // JACKPOT
		}
		else if (sections[0] == sections[1] && sections[1] == sections[2])
		{
			return 2; // MEDIUM: три одинаковых обычных секции
		}
		else if (sections[0] == sections[1] || sections[1] == sections[2] || sections[0] == sections[2])
		{
			return 1; // SMALL: ровно две совпавшие секции
		}
		else
		{
			return 0; // LOSS
		}
	}
}
