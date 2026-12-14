using UnityEngine;

public class NPCstateBlownAway : NPCstateAbstract
{
	public NPCstateBlownAway(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;
	}
	public override void OnEnter()
	{
		_NPClivingBeing.ChangeRigidBodyKinematic(false);
	}
}
