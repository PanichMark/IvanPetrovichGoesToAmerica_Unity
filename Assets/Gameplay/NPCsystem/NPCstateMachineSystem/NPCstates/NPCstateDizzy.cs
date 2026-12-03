using UnityEngine;

public class NPCstateDizzy : NPCstateAbstract
{
	public NPCstateDizzy(NPCmovementController NPCmovementController)
	{
		_NPCmovementController = NPCmovementController;
		_NPCmovementController.StopAnchorMove();
		_NPCmovementController.TurnNavmeshOff();
	
	}
}
