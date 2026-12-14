using UnityEngine;

public class NPCstateReloading : NPCstateAbstract
{
	public NPCstateReloading(NPClivingBeing NPClivingBeing, NPCstateMachineController npcStateMachineController, NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCStateMachineController = npcStateMachineController;
		_NPCmovementController = NPCmovementController;
	}
	public override void OnEnter()
	{

	}

	/*
	 *	перезаряжем Ranged оружие NPCweaponController
	 */

	/* Neutral Aggresive
 * 5)если игрок дальше XX метров то Chasing
 * 
 * Neutral Aggresive
 * 6)если игрок ближе XX метров то Attacking
 * 
 * 
 * Peaceful Neutral Aggresive
 * 13) если подцепили арбалетом то Hooked
 * 
 * Peaceful Neutral Aggresive
 * 14) если выстрелили ногой то Staggered
 * 
 * Peaceful Neutral Aggresive
 * 15) если толкнули ногой то KnockedOff
 * 
 * Peaceful Neutral Aggresive
 * 16) если Дыхание Джина то BlownAway
 * 
 * Peaceful Neutral Aggresive
 * 17) если ИскраТеслы то ElectroShocked
 * 
 * Peaceful Neutral Aggresive
 * 18) если под ногами нет земли то Falling
 * 
 * Peaceful Neutral Aggresive
 * 20) если транквилизатор то Dizzy
 * 
 * Peaceful Neutral Aggresive
 * 23) если убили с 1 удара то Dead
 */
}
