using UnityEngine;

public class NPCstateHooked : NPCstateAbstract
{
	public NPCstateHooked(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;


		_NPCmovementController.StopAnchorMove();
		//_NPCmovementController.TurnNavmeshOff();
	}
	public override void OnEnter()
	{
		_NPClivingBeing.ChangeRigidBodyKinematic(false);

		_NPCmovementController.StopAnchorMove();
	}
	/* 
* НЕПОНЯТНО!
*/
}
