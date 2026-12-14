public class NPCstateDead : NPCstateAbstract
{
	public NPCstateDead(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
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
		_NPClivingBeing.SetNPCtoUnresponsive();
		_NPClivingBeing.SetNPCtoDead();
	}
}