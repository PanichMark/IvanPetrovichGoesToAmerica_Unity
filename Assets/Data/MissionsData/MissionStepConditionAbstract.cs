using UnityEngine;

public abstract class MissionStepConditionAbstract : ScriptableObject
{
	[SerializeField] protected int GoToNextStep;


	//protected GameObject _stepConditionOwner;
	protected bool _isConditionMet;
	public bool IsConditionMet => _isConditionMet;

	protected MissionStep _missionStepAbstract;

	public MissionStep MissionStepAbstract => _missionStepAbstract;
	public bool IsActive => _missionStepAbstract.IsCurrentStep;

	public abstract void ResetStepConditionBySystem();
	public abstract void ResetStepConditionByReturning();

	public void Initialize(MissionStep missionStepAbstract)
	{
		_missionStepAbstract = missionStepAbstract;
	}
}