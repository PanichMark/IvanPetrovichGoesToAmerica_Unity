using UnityEngine;

[RequireComponent(typeof(Collider))]
public class MissionStepConditionObjectsInsideZoneRegistrationOwner : MonoBehaviour
{
	[SerializeField] private MissionStepConditionAbstract _linkedMissionCondition;
	public MissionStepConditionAbstract LinkedMissionCondition => _linkedMissionCondition;
	private GameObject _playerSpine;

	[SerializeField] private bool _updateZoneStatus;
	[SerializeField] private bool _isSubjectPlayer;
	private GameObject _player;
	private MissionsManager _missionsManager;

	private void Start()
	{
		_missionsManager = ServiceLocator.Resolve<MissionsManager>();
		_playerSpine = ServiceLocator.Resolve(ServiceLocatorPlayerGameObjectsEnum.PlayerSpineBone);
		if (_isSubjectPlayer)
		{
			_player = ServiceLocator.Resolve(ServiceLocatorPlayerGameObjectsEnum.Player);
			RegisterTrackedSubject(_player);
		}

		// Говорим условию: "Я — твоя зона, зафиксируй меня как Owner"
		if (_linkedMissionCondition is MissionStepConditionObjectsInsideZone condition)
		{
			condition.InitializeWithZone(gameObject, _updateZoneStatus);
		}
	}

	public void RegisterTrackedSubject(GameObject subject)
	{
		if (_linkedMissionCondition is MissionStepConditionObjectsInsideZone condition)
		{
		
			condition.RegisterTrackedSubject(subject);
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		//Debug.Log(other.name);
		if (_linkedMissionCondition is MissionStepConditionObjectsInsideZone condition)
		{
			GameObject target = null;

			// Передаем того, кто реально вышел из триггера
			if (other.TryGetComponent<MissionStepConditionObjectsInsideZoneRegistrationSubject>(out _))
			{
				target = HasRequiredComponent(other.gameObject);

				if (target != null)
				{
					condition.ReportSubjectEntered(target); // Условие получит именно тот объект, где лежит скрипт
															//Debug.Log(_missionsManager.ActiveMission.MissionSteps[_missionsManager.CurrentStepIndex].Conditions[0].GetType());
				}
			}

			if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
			{
				//Debug.Log("ITS PLAYER");
				GameObject playerCarrying = null;

				playerCarrying = HasRequiredComponent(_playerSpine);
				//Debug.Log(playerCarrying);
				if (playerCarrying != null)
				{
					condition.ReportSubjectEntered(playerCarrying);
				}
			}

			if (_missionsManager.ActiveMission.MissionSteps[_missionsManager.CurrentStepIndex].Conditions[0] is not MissionStepConditionObjectInteracted)
			{
				// so basically the thing is -
				// its for the returning to releasing ChickenCage in BistroOwner MissionSteps
				// if player has to pick up up AGAIN 
				// and if he triggers the ObjectsInsideZone withOUT the cage
				// it DOESNT count!

				if (_isSubjectPlayer && other.gameObject == _player)
				{
					condition.ReportSubjectEntered(_player);
				}
			}

		}
	}

	private void OnTriggerExit(Collider other)
	{
		if (_linkedMissionCondition is MissionStepConditionObjectsInsideZone condition)
		{
			GameObject target = null;

			if (other.TryGetComponent<MissionStepConditionObjectsInsideZoneRegistrationSubject>(out _))
			{

				// Передаем того, кто реально вышел из триггера
				target = HasRequiredComponent(other.gameObject);

				if (target != null)
				{
					condition.ReportSubjectExited(target); // Условие получит именно тот объект, где лежит скрипт
				}
			}

			if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
			{
				GameObject playerCarrying = null;

				playerCarrying = HasRequiredComponent(_playerSpine);

				if (playerCarrying != null)
				{
					condition.ReportSubjectExited(playerCarrying);
				}
			}

			if (_missionsManager.ActiveMission.MissionSteps[_missionsManager.CurrentStepIndex].Conditions[0] is not MissionStepConditionObjectInteracted)
			{
				// so basically the thing is -
				// its for the returning to releasing ChickenCage in BistroOwner MissionSteps
				// if player has to pick up up AGAIN 
				// and if he triggers the ObjectsInsideZone withOUT the cage
				// it DOESNT count!

				if (_isSubjectPlayer && other.gameObject == _player)
				{
					condition.ReportSubjectExited(_player);
				}
			}
		}
	}

	private GameObject HasRequiredComponent(GameObject obj)
	{
		// Все компоненты типа на самом объекте, не первый попавшийся
		var componentsOnSelf = obj.GetComponents<MissionStepConditionObjectsInsideZoneRegistrationSubject>();
		foreach (var c in componentsOnSelf)
		{
			if (c.Owner.LinkedMissionCondition == _linkedMissionCondition)
				return obj;
		}

		var parent = obj.transform.parent;
		if (parent != null)
		{
			var componentsOnParent = parent.GetComponents<MissionStepConditionObjectsInsideZoneRegistrationSubject>();
			foreach (var c in componentsOnParent)
			{
				if (c.Owner.LinkedMissionCondition == _linkedMissionCondition)
					return parent.gameObject;
			}
		}

		if (obj == _playerSpine)
		//if (obj.layer == LayerMask.NameToLayer("Player"))
		{
			var allChildren = _playerSpine.GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (var child in allChildren)
			{
				var componentsOnChild = child.GetComponents<MissionStepConditionObjectsInsideZoneRegistrationSubject>();
				foreach (var c in componentsOnChild)
				{
					if (c.Owner.LinkedMissionCondition == _linkedMissionCondition)
						return child.gameObject;
				}
			}
		}

		return null;
	}
}