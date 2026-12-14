using UnityEngine;

public class NPCstateDying : NPCstateAbstract
{
	public NPCstateDying(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;


	}
	public override void OnEnter()
	{
		_NPCmovementController.StopAnchorMove();
		_NPCmovementController.TurnNavmeshOff();

		_NPClivingBeing.SetNPCtoUnresponsive();
		_NPCmovementController.StopDizziness();
		_NPCmovementController.WaitForDying();
	}
}
