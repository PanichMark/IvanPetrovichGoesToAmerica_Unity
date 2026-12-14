using UnityEngine;

public class NPCstateDying : NPCstateAbstract
{
	public NPCstateDying(NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{

	
	_NPCmovementController = NPCmovementController;
		_NPCmovementController.StopAnchorMove();
		_NPCmovementController.TurnNavmeshOff();
	}
	public override void OnEnter()
	{

	}
}
