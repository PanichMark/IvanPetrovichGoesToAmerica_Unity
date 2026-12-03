using UnityEngine;

public class NPCstateDying : NPCstateAbstract
{
	public NPCstateDying(NPCmovementController NPCmovementController)
	{
		_NPCmovementController = NPCmovementController;
		_NPCmovementController.StopAnchorMove();
		_NPCmovementController.TurnNavmeshOff();
	}
}
