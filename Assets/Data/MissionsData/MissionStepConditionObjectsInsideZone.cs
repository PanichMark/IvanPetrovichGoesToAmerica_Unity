using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ObjectsInsideZone", menuName = "Missions/StepConditions/ObjectsInsideZone")]
public class MissionStepConditionObjectsInsideZone : MissionStepConditionAbstract, IMissionStepConditionWithProgress
{
	// Основной список: кто должен быть внутри (заполняется Required-скриптами только если пуст)
	private readonly List<GameObject> _registeredObjects = new();

	// Временный список: кто сейчас физически внутри (сбрасывается всегда)
	private readonly List<GameObject> _objectsCurrentlyInside = new();

	private bool _updateZoneStatus;
	public event Action<int, int> OnStepConditionProgressUpdated;

	/*
	public override bool IsConditionMet()
	{
		return _isConditionMet;
	}
	*/

	public override void ResetStepConditionBySystem()
	{
		//Debug.Log($"[Условие][RESET] Сброс шага. Очистка временных списков.");
		//Debug.Log("CLEAR ZONE REGISTER");
		_isConditionMet = false;
		_registeredObjects.Clear();
		_objectsCurrentlyInside.Clear();



		// ВАЖНО: Не очищаем _registeredObjects здесь насовсем, иначе потеряем данные дизайнера.
		// Но очищаем текущее состояние для теста.
	}

	public void RegisterTrackedSubject(GameObject obj)
	{
		if (_isConditionMet) return;
		//Debug.Log("HOW MANY!" + _registeredObjects.Count + obj.name);
		// Защита от дубликатов при многократных стартах в редакторе
		if (!_registeredObjects.Contains(obj))
		{
			//Debug.Log("---");
			//Debug.Log(this.name);
			//Debug.Log(obj.name);
			

			_registeredObjects.Add(obj);

			//Debug.Log(_registeredObjects.Count);
			//Debug.Log("---");
			//Debug.Log($"[Условие][Init] Зарегистрирован Required-объект: {obj.name}. Всего в списке ожидания: {_registeredObjects.Count}");
		}
	}

	public void InitializeWithZone(GameObject zoneObj, bool  shouldUpdateZoneStatus)
	{
		
		
		_updateZoneStatus = shouldUpdateZoneStatus;
		//_stepConditionOwner = zoneObj;
		//Debug.Log($"[Условие][Init] Владелец (ZoneMain) зафиксирован: {_stepConditionOwner.name}");
	}

	public void ReportSubjectEntered(GameObject obj)
	{
		if (_isConditionMet) return;

		if (_registeredObjects.Contains(obj) && !_objectsCurrentlyInside.Contains(obj))
		{
			_objectsCurrentlyInside.Add(obj);

			int remaining = _registeredObjects.Count - _objectsCurrentlyInside.Count;
			if (_updateZoneStatus)
			{
				OnStepConditionProgressUpdated?.Invoke(_objectsCurrentlyInside.Count, _registeredObjects.Count);
			}
			Debug.Log($"[Условие][Вход] Объект: {obj.name}. Внутри: {_objectsCurrentlyInside.Count}/{_registeredObjects.Count}. Осталось: {remaining}");

			if (remaining == 0 && _registeredObjects.Count > 0)
			{
				CompleteMission();
			}
		}
	}

	public void ReportSubjectExited(GameObject obj)
	{
		if (_isConditionMet) return;

		if (_objectsCurrentlyInside.Contains(obj))
		{
			_objectsCurrentlyInside.Remove(obj);

			int remaining = _registeredObjects.Count - _objectsCurrentlyInside.Count;
			if (_updateZoneStatus)
			{
				OnStepConditionProgressUpdated?.Invoke(_objectsCurrentlyInside.Count, _registeredObjects.Count);
			}
			//Debug.Log($"[Условие][Выход] Объект: {obj.name}. Внутри: {_objectsCurrentlyInside.Count}/{_registeredObjects.Count}. Осталось: {remaining}");
		}
	}

	private void CompleteMission()
	{
		if (_isConditionMet) return;
		if (!IsActive) return;

		_isConditionMet = true;
		_missionStepAbstract.OnStepCompleted(GoToNextStep);
		//Debug.Log($"[Условие] УСПЕХ! Все объекты внутри {_stepConditionOwner.name}. Шаг выполнен.");
		//NotifyMissionManagerOnStepCompletion();
	}

	public override void ResetStepConditionByReturning()
	{
		_isConditionMet = false;
	}


}