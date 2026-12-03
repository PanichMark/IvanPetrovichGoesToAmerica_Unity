using UnityEngine;

public class NPCmovementAnimationController : MonoBehaviour
{
	private NPCmovementController _NPCmovementController;
	private NPCstateMachineController _NPCstateMachineController;

	private string _currentNPCmovementAnimation;
	private Animator _NPCanimator;

	public void Initialize(
		NPCmovementController NPCmovementController,
		NPCstateMachineController NPCstateMachineController,
		Animator NPCanimator)
	{
		_NPCmovementController = NPCmovementController;
		_NPCstateMachineController = NPCstateMachineController;
		_NPCanimator = NPCanimator;

		_NPCstateMachineController.OnNewNPCstate += HandleMovementStateChanged;
	}

	private void HandleMovementStateChanged(NPCstateTypes newNPCstate)
	{
		if (newNPCstate == NPCstateTypes.Carried)
		{
			ChangeNPCmovementAnimationSlowly(AnimationsHumanoidStationaryActions.StationaryAction_Special_Carried.ToString());
		}
		if (newNPCstate == NPCstateTypes.Dizzy)
		{
			ChangeNPCmovementAnimationSlowly(AnimationsHumanoidStationaryActions.StationaryAction_Special_Dizzy.ToString());
		}
		if (newNPCstate == NPCstateTypes.Unconscious)
		{
			ChangeNPCmovementAnimationImmediately(AnimationsHumanoidStationaryActions.StationaryAction_Special_Unconscious.ToString());
		}
		if (newNPCstate == NPCstateTypes.Dying)
		{
			ChangeNPCmovementAnimationSlowly(AnimationsHumanoidStationaryActions.StationaryAction_Special_Dying.ToString());
		}
		if (newNPCstate == NPCstateTypes.Dead)
		{
			ChangeNPCmovementAnimationImmediately(AnimationsHumanoidStationaryActions.StationaryAction_Special_Dead.ToString());
		}
	}


	private void ChangeNPCmovementAnimationSlowly(string animation, float crossfade = 0.2f)
	{
		if (_currentNPCmovementAnimation != animation)
		{
			_currentNPCmovementAnimation = animation;
			_NPCanimator.CrossFade(animation, crossfade);
		}
	}

	private void ChangeNPCmovementAnimationImmediately(string animation, float crossfade = 0)
	{
		if (_currentNPCmovementAnimation != animation)
		{
			_currentNPCmovementAnimation = animation;
			_NPCanimator.CrossFade(animation, crossfade);
		}
	}
}
