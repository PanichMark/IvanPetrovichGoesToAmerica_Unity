using UnityEngine;

public class NPCstateUnconscious: NPCstateAbstract
{
	public  NPCstateUnconscious(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;
	}
	public override void OnEnter()
	{
		_NPCmovementController.StopAnchorMove();
		_NPCmovementController.TurnNavmeshOff();

		_NPClivingBeing.ConvertToPickableObject();
		_NPClivingBeing.SetNPCtoUncnouncinous();
	}
}
