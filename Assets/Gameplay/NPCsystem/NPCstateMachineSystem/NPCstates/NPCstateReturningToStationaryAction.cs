using UnityEngine;

public class NPCstateReturningToStationaryAction : NPCstateAbstract
{
	public NPCstateReturningToStationaryAction(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;
	}
	public override void OnEnter()
	{

	}
}
