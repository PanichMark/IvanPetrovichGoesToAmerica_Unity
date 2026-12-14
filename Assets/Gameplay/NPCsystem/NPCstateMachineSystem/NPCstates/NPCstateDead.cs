public class NPCstateDead : NPCstateAbstract
{
	public NPCstateDead(NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{

	
	_NPCmovementController = NPCmovementController;
		_NPCmovementController.StopAnchorMove();
		_NPCmovementController.TurnNavmeshOff();
	}
	public override void OnEnter()
	{

	}
}