using UnityEngine;

public class NPCstateDizzy : NPCstateAbstract
{
	public NPCstateDizzy(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;



	
	}
	public override void OnEnter()
	{
		_NPCmovementController.StopAnchorMove();
		_NPCmovementController.TurnNavmeshOff();

		_NPClivingBeing.PrePickableSetUp();
		_NPCmovementController.WaitForDizziness();
		_NPClivingBeing.SetNPCtoUncnouncinous();
	}
}
