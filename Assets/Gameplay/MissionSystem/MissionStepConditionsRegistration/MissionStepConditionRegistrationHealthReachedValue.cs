using UnityEngine;
using System.Collections.Generic;

public class MissionStepConditionRegistrationHealthReachedValue : MonoBehaviour
{
	[SerializeField] private MissionStepConditionAbstract _linkedMissionCondition;

	[SerializeField] private bool _isPlayerHealth;

	[SerializeField] private float _targetHealthValue;

	private PlayerHealthController _playerHealthController;
	private NPChealthController _NPChealthController;

	private void Start()
	{
		if (_isPlayerHealth)
		{
			_playerHealthController = ServiceLocator.Resolve<PlayerHealthController>();
	
			_playerHealthController.OnHealthChanged += HandleHealthChanged;
			
		}
		else
		{


			_NPChealthController = GetComponent<NPChealthController>();
			//Debug.Log(_NPChealthController);

			_NPChealthController.OnHealthChanged += HandleHealthChanged;
		
			
		}
	}

	private void HandleHealthChanged(float currentHealth)
	{
		//Debug.Log(1);

		if (_linkedMissionCondition is not MissionStepConditionHealthReachedValue healthCondition) return;
		//Debug.Log(2);
		if (healthCondition.IsConditionMet) return;
		//Debug.Log(3);

		if (currentHealth <= _targetHealthValue)
		{
			//Debug.Log(4);
			healthCondition.CompleteCondition();
		}
	}

	private void OnDestroy()
	{

		if (_isPlayerHealth)
		{
			_playerHealthController.OnHealthChanged -= HandleHealthChanged;
		}
		else
		{
			_NPChealthController.OnHealthChanged -= HandleHealthChanged;
		}
	}
}