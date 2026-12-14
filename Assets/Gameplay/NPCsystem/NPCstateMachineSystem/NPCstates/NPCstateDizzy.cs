using UnityEngine;

public class NPCstateDizzy : NPCstateAbstract
{
	public NPCstateDizzy(NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{

	
	_NPCmovementController = NPCmovementController;
		_NPCmovementController.StopAnchorMove();
		_NPCmovementController.TurnNavmeshOff();
	
	}
	public override void OnEnter()
	{

	}
}
