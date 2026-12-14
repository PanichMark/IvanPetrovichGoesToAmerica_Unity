using UnityEngine;

public class NPCstateUnconscious: NPCstateAbstract
{
	public  NPCstateUnconscious(NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
    {

    }
	public override void OnEnter()
	{
		
		_NPCmovementController.StopAnchorMove();
		_NPCmovementController.TurnNavmeshOff();
	}
}
