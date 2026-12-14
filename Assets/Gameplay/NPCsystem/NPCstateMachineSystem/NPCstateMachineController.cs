using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NPCstateMachineController : MonoBehaviour
{
	public delegate void NPCstateHandler(NPCstateTypes newState);
	public event NPCstateHandler OnNewNPCstate;

	[SerializeField] private NPCstateTypes _initialState = NPCstateTypes.StationaryAction;


	private NPCmovementController _NPCmovementController;
	//[SerializeField] private List<GameObject> _anchorPoints = new List<GameObject>();
	

	private NPCstateAbstract _NPCstate;
	private NPClivingBeing _NPClivingBeing;



	public NPCstateTypes CurrentNPCState { get; private set; }
	public NPCstateTypes PreviousNPCState { get; private set; }

	//public List<GameObject> AnchorPoints => _anchorPoints;



	public void Initialize(
		NPClivingBeing NPClivingBeing,
		NPCmovementController NPCmovementController)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCmovementController= NPCmovementController;

		SetNPCState(_initialState);
	}

	private void Update()
	{
		_NPCstate.Update();
	}

	public void SetNPCState(NPCstateTypes NPCstateType)
	{
		NPCstateAbstract newState;

		PreviousNPCState = CurrentNPCState;		



		if (NPCstateType == NPCstateTypes.StationaryAction)
		{
			newState = new NPCstateStationaryAction(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Patrolling)
		{
			newState = new NPCstatePatrolling(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.ReturningToStationaryAction)
		{
			newState = new NPCstateReturningToStationaryAction(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Interested)
		{
			newState = new NPCstateInterested(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Alarmed)
		{
			newState = new NPCstateAlarmed(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Chasing)
		{
			newState = new NPCstateChasing(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Attacking)
		{
			newState = new NPCstateAttacking(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Reloading)
		{
			newState = new NPCstateReloading(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Searching)
		{
			newState = new NPCstateSearching(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Huddled)
		{
			newState = new NPCstateHuddled(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Hysteric)
		{
			newState = new NPCstateHysteric(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Fleeing)
		{
			newState = new NPCstateFleeing(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Strangled)
		{
			newState = new NPCstateStrangled(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Hooked)
		{
			newState = new NPCstateHooked(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Staggered)
		{
			newState = new NPCstateStaggered(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.KnockedOff)
		{
			newState = new NPCstateKnockedOff(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.BlownAway)
		{
			newState = new NPCstateBlownAway(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.ElectroShocked)
		{
			newState = new NPCstateElectroShocked(_NPClivingBeing, this, _NPCmovementController);
		}		
		else if (NPCstateType == NPCstateTypes.Falling)
		{
			newState = new NPCstateFalling(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.StandingUp)
		{
			newState = new NPCstateStandingUp(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Carried)
		{
			newState = new NPCstateCarried(_NPClivingBeing, this, _NPCmovementController);
		}
		else if (NPCstateType == NPCstateTypes.Dizzy)
		{
			if (_NPClivingBeing.IsNPCunresponsive == false)
			{
				newState = new NPCstateDizzy(_NPClivingBeing, this, _NPCmovementController);

				_NPCmovementController.WaitForDizziness();
				//_NPClivingBeing.SetNPCtoUnresponsive();

			}
			else if (_NPClivingBeing.IsNPCdead)
			{
				newState = new NPCstateDead(_NPClivingBeing, this, _NPCmovementController);

				_NPClivingBeing.ConvertToPickableObject();
				_NPClivingBeing.SetNPCtoUnresponsive();
				_NPClivingBeing.SetNPCtoDead();
			}
			else
			{
				return;
			}

			if (_NPClivingBeing.IsNPCunresponsive)
			{
				return;
			}
		}
		else if (NPCstateType == NPCstateTypes.Unconscious)
		{
			newState = new NPCstateUnconscious(_NPClivingBeing, this, _NPCmovementController);

			_NPClivingBeing.ConvertToPickableObject();
			_NPClivingBeing.SetNPCtoUnresponsive();
		}
		else if (NPCstateType == NPCstateTypes.Dying)
		{
			if (_NPClivingBeing.IsNPCunresponsive == false)
			{
				newState = new NPCstateDying(_NPClivingBeing, this, _NPCmovementController);
				_NPClivingBeing.SetNPCtoUnresponsive();
				_NPCmovementController.StopDizziness();
				_NPCmovementController.WaitForDying();

				
			}
			else
			{
				newState = new NPCstateDead(_NPClivingBeing, this, _NPCmovementController);

				_NPClivingBeing.ConvertToPickableObject();
				_NPClivingBeing.SetNPCtoUnresponsive();
				_NPClivingBeing.SetNPCtoDead();

			
			}

			if (_NPClivingBeing.IsNPCdead)
			{
				return;
			}
		}
		else if (NPCstateType == NPCstateTypes.Dead)
		{
			newState = new NPCstateDead(_NPClivingBeing, this, _NPCmovementController);

			_NPClivingBeing.ConvertToPickableObject();
			_NPClivingBeing.SetNPCtoUnresponsive();
			_NPClivingBeing.SetNPCtoDead();			
		}
		else
		{
			Debug.Log("Invalid state type!");
			return;
		}

		_NPCstate = newState;
		CurrentNPCState = NPCstateType;
		Debug.Log($"{gameObject.name} NewState: {_NPCstate.ToString()}");
		OnNewNPCstate?.Invoke(NPCstateType);
		//_NPCabstract.ShowNPCcurrentState(CurrentNPCState);
	}
}