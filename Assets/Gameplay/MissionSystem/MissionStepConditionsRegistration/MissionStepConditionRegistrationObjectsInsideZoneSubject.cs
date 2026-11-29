using UnityEngine;

public class MissionStepConditionRegistrationObjectsInsideZoneSubject : MonoBehaviour
{
	[SerializeField] private MissionStepConditionRegistrationObjectsInsideZoneOwner _owner;
	public MissionStepConditionRegistrationObjectsInsideZoneOwner Owner => _owner;

	private void Start()
	{
		_owner.RegisterTrackedSubject(gameObject);
		
	}
}