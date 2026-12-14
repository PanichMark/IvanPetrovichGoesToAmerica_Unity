using UnityEngine;

public class NPCstateStandingUp : NPCstateAbstract
{
	public NPCstateStandingUp(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;
	}
	public override void OnEnter()
	{
		_NPClivingBeing.ChangeRigidBodyKinematic(true);
	}
}
