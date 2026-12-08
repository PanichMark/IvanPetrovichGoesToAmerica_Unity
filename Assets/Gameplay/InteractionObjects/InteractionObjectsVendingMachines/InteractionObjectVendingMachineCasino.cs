using UnityEngine;

public class InteractionObjectVendingMachineCasino : InteractionObjectVendingMachine
{
	[Header("Casino Prizes")]
	[SerializeField] private int _prize2Same;
	[SerializeField] private int _prize3Same;
	[SerializeField] private int _prizeJackpot;

	[Header("Casino Objects")]
	[SerializeField] private GameObject _slot1;
	[SerializeField] private GameObject _slot2;
	[SerializeField] private GameObject _slot3;

	[SerializeField] private GameObject _handle;
}
