using UnityEngine;

public class NPCstateHuddled : NPCstateAbstract
{
    public NPCstateHuddled(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;
	}
	public override void OnEnter()
	{
		_NPClivingBeing.gameObject.tag = "Untagged";
	}

	/*
	 *	сворачиваемся в клубок и плачем
	 */

	/* 
     * Peaceful 
	 * 1) если тревога дошла до 0 и не было AnchorPoints то StationaryAction
	 * 
	 * Peaceful 
	 * 2) если тревога дошла до 0 и были AnchorPoints то Patrolling
	 * 
     * Peaceful 
     * 12) если начали душить то Strangled
     * 
     * Peaceful 
     * 13) если подцепили арбалетом то Hooked
     * 
     * Peaceful 
     * 14) если выстрелили ногой то Staggered
     * 
     * Peaceful 
     * 15) если толкнули ногой то KnockedOff
     * 
     * Peaceful 
     * 16) если Дыхание Джина то BlownAway
     * 
     * Peaceful 
     * 17) если ИскраТеслы то ElectroShocked
     * 
     * Peaceful 
     * 18) если под ногами нет земли то Falling
     * 
     * Peaceful 
     * 20) если транквилизатор то Dizzy
     * 
     * Peaceful 
     * 23) если убили с 1 удара то Dead
     */
}
