using UnityEngine;

public class MissionStepConditionRegistrationNPCstateChanged : MonoBehaviour
{
	[SerializeField] private MissionStepConditionAbstract _linkedMissionCondition;

	[SerializeField] private NPCstateTypes _goalState;

	private NPCstateMachineController _stateMachine;

	private void Start()
	{
		_stateMachine = GetComponent<NPCstateMachineController>();


		_stateMachine.OnNewNPCstate += HandleStateChanged;
	}

	private void HandleStateChanged(NPCstateTypes newState)
	{
		if (_linkedMissionCondition is MissionStepConditionNPCstateChanged stateCondition)
		{
			if (newState == _goalState)
			{
				stateCondition.CheckState(newState);
			}
		}
	}

	private void OnDestroy()
	{
	
			_stateMachine.OnNewNPCstate -= HandleStateChanged;
		
	}
}