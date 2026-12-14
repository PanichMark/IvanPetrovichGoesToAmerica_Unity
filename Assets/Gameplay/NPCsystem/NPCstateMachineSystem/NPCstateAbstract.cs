public abstract class NPCstateAbstract
{
	protected NPCstateMachineController _NPCStateMachineController;
	protected NPCmovementController _NPCmovementController;

	//public NPCstateAbstract(NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
//	{
		//_NPCStateMachineController = npcStateMachineController;
		//this.animationDuration = animationDuration;

		//_NPCmovementController = NPCmovementController;
	//}

	public virtual void Update()
	{

	}

	public virtual void OnEnter()
	{

	}

	public virtual void OnExit()
	{

	}
}