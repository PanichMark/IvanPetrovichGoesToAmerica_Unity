using UnityEngine;

public class NPCstateAttacking : NPCstateAbstract
{
    public NPCstateAttacking(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;
	}
	public override void OnEnter()
	{

	}
	/*
	 *	атакуем оружием из NPCweaponController
	 */

	/* Neutral Aggresive
     * 5)если игрок дальше XX метров то Chasing
     * 
     * Neutral Aggresive
     * 7) Если Ranged оружие то Reloading
     * 
     * Neutral Aggresive
     * 13) если подцепили арбалетом то Hooked
     * 
     * Neutral Aggresive
     * 14) если выстрелили ногой то Staggered
     * 
     * Neutral Aggresive
     * 15) если толкнули ногой то KnockedOff
     * 
     * Neutral Aggresive
     * 16) если Дыхание Джина то BlownAway
     * 
     * Neutral Aggresive
     * 17) если ИскраТеслы то ElectroShocked
     * 
     * Neutral Aggresive
     * 18) если под ногами нет земли то Falling
     * 
     * Neutral Aggresive
     * 20) если транквилизатор то Dizzy
     * 
     * Neutral Aggresive
     * 23) если убили с 1 удара то Dead
     */
}
