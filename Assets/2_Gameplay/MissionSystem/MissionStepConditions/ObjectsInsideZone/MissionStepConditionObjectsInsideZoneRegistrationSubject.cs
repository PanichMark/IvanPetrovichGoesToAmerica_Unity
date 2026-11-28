using UnityEngine;

public class MissionStepConditionObjectsInsideZoneRegistrationSubject : MonoBehaviour
{
	[SerializeField] private MissionStepConditionObjectsInsideZoneRegistrationOwner _owner;
	public MissionStepConditionObjectsInsideZoneRegistrationOwner Owner => _owner;

	private void Start()
	{
		_owner.RegisterTrackedSubject(gameObject);
		
	}
}