public class NPCstateStrangled : NPCstateAbstract
{
	public NPCstateStrangled(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;

	
		//_NPCmovementController.TurnNavmeshOff();
	}

	public override void OnEnter()
	{
		_NPCmovementController.StopAnchorMove();
	}

		/*
	 *	NPC в процессе удушения
	 */

		/* 
	 * Peaceful Neutral Aggresive
	 * 4) если отпустили кнопку в процессе удушения то Alarmed
	 * 
	 * 22)Если додушили то Unconscious
	 */
	}
