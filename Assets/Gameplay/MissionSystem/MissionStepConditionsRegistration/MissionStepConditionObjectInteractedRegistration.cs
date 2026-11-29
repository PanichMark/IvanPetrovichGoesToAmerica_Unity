using UnityEngine;

public class MissionStepConditionObjectInteractedRegistration : MonoBehaviour
{
	private IInteractable _interactable;

	[SerializeField] private MissionStepConditionAbstract _linkedMissionCondition;

	private void Start()
	{
		_interactable = GetComponent<IInteractable>();
		_interactable.OnInteract += TriggerInteraction;
	}

	public void TriggerInteraction()
	{
		//Debug.Log("INTERACTED!!!!!");

		if (_linkedMissionCondition is MissionStepConditionObjectInteracted interactionCondition)
		{
			interactionCondition.OnPlayerInteracted(gameObject);
		}
	}
}