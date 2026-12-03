using UnityEngine;

public class PlayerMovementAnimationController : MonoBehaviour
{
	private GameController _gameController;
	private IInputDevice _inputDevice;
	
	private PlayerBehaviourController _playerBehaviour;
	private PlayerMovementStateMachineController _playerMovementStateMachineController;
	private PlayerCameraStateMachineController _playerCameraStateMachineController;
	private string _currentPlayerMovementAnimation;
	private Animator _playerAnimator;
	private PlayerMovementController _playerMovementController;

	public void Initialize(
		GameController gameController,
		IInputDevice inputDevice,
		PlayerBehaviourController playerBehaviour,
		PlayerMovementController playerMovementController,
		PlayerMovementStateMachineController playerMovementStateMachineController,
		PlayerCameraStateMachineController playerCameraStateMachineController,
		GameObject player)
	{
		_gameController = gameController;
		_inputDevice = inputDevice;
		_playerBehaviour = playerBehaviour;
		_playerMovementController = playerMovementController;
		_playerMovementStateMachineController = playerMovementStateMachineController;
		_playerCameraStateMachineController = playerCameraStateMachineController;
		_playerAnimator = player.GetComponent<Animator>();

		_playerMovementStateMachineController.OnChangeMovementState += HandleMovementStateChanged;

		ChangePlayerMovementAnimation(AnimationsHumanoidStationaryActions.StationaryAction_IdleStanding.ToString());

		_playerMovementController.OnChangePlayerMovementSpeedChangedByPickable += ChangeMovementAnimationsSpeed;

		_playerMovementController.OnMovementSpeedChangedByStateMachine += () =>
		{
			ChangeMovementAnimationsSpeed(1);
		};
	}

	private void HandleMovementStateChanged(PlayerMovementStateTypes newStateType)
	{
		if (!_gameController.IsPlayerDead)
		{
			if (newStateType == PlayerMovementStateTypes.PlayerIdleStanding)
			{
				ChangePlayerMovementAnimation(AnimationsHumanoidStationaryActions.StationaryAction_IdleStanding.ToString());
			}
			else if (newStateType == PlayerMovementStateTypes.PlayerWalkingStanding)
			{
				if (_playerBehaviour.IsPlayerArmed || _playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
				{
					if (_inputDevice.GetKeyUp())
					{
						ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Walking_Forward.ToString());
					}
					else if (_inputDevice.GetKeyDown())
					{
						ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Walking_Backward.ToString());
					}

					if (_inputDevice.GetKeyRight())
					{
						ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Walking_Right.ToString());
					}
					else if (_inputDevice.GetKeyLeft())
					{
						ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Walking_Left.ToString());
					}
				}
				else
				{
					ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Walking_Forward.ToString());
				}
			}
			else if (newStateType == PlayerMovementStateTypes.PlayerRunning)
			{
				if (_playerBehaviour.IsPlayerArmed || _playerCameraStateMachineController.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
				{
					if (_inputDevice.GetKeyUp())
					{
						ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Running_Forward.ToString());
					}
					else if (_inputDevice.GetKeyDown())
					{
						ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Running_Backward.ToString());
					}

					if (_inputDevice.GetKeyRight())
					{
						ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Running_Right.ToString());
					}
					else if (_inputDevice.GetKeyLeft())
					{
						ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Running_Left.ToString());
					}
				}
				else
				{
					ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Running_Forward.ToString());
				}
			}
			else if (newStateType == PlayerMovementStateTypes.PlayerJumping)
			{
				ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Jumping.ToString());
			}
			else if (newStateType == PlayerMovementStateTypes.PlayerFalling)
			{
				ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Falling.ToString());
			}
			else if (newStateType == PlayerMovementStateTypes.PlayerIdleCrouhcing)
			{
				ChangePlayerMovementAnimation(AnimationsHumanoidStationaryActions.StationaryAction_IdleCrouching.ToString());
			}
			else if (newStateType == PlayerMovementStateTypes.PlayerWalkingCrouching)
			{
				ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Crouching_Forward.ToString());
			}
			else if (newStateType == PlayerMovementStateTypes.PlayerSliding)
			{
				ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_Sliding.ToString());
			}
			else if (newStateType == PlayerMovementStateTypes.PlayerLedgeClimbingStanding)
			{
				ChangePlayerMovementAnimation(AnimationsHumanoidMovement.Movement_LedgeClimbingStanding.ToString());
			}
			else if (newStateType == PlayerMovementStateTypes.PlayerStranglingNPC)
			{
				ChangePlayerMovementAnimation(AnimationsHumanoidStationaryActions.StationaryAction_IdleStanding.ToString());
			}
		}
	}

	private void ChangePlayerMovementAnimation(string animation, float crossfade = 0.2f)
	{
		if (_currentPlayerMovementAnimation != animation)
		{
			_currentPlayerMovementAnimation = animation;
			_playerAnimator.CrossFade(animation, crossfade);
		}
	}

	private void ChangeMovementAnimationsSpeed(float speed)
	{
		_playerAnimator.SetFloat("Speed", speed);
	}

	public void PlayerDeathAnimation()
	{
		ChangePlayerMovementAnimation(AnimationsHumanoidStationaryActions.StationaryAction_Special_Dying.ToString());
	}
}