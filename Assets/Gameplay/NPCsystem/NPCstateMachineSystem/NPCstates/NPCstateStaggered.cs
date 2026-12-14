using UnityEngine;

public class NPCstateStaggered : NPCstateAbstract
{
	public NPCstateStaggered(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;
	}
	public override void OnEnter()
	{

	}
}
