using UnityEngine;

public class NPCstateUnconscious: NPCstateAbstract
{
	public NPCstateUnconscious(NPCmovementController NPCmovementController)
	{
		_NPCmovementController = NPCmovementController;
		_NPCmovementController.StopAnchorMove();
		_NPCmovementController.TurnNavmeshOff();
	}
}
