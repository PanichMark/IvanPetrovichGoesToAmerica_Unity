using UnityEngine;
using System.Collections;

public class PlayerMovementController : MonoBehaviour, IJsonSaveLoad
{
	public delegate void MovementStateHandler(PlayerMovementStateTypes playerMovementStateType);
	public event MovementStateHandler OnSendSignalToPlayerMovementStateMachine;

	private Bootstrap _bootstrap;
	private PlayerBehaviourController _playerBehaviour;

	
	public delegate void MovementSpeedStateMachineHandler();
	public event MovementSpeedStateMachineHandler OnMovementSpeedChangedByStateMachine;

	public delegate void MovementSpeedPickableHandler(float speed);
	public event MovementSpeedPickableHandler OnChangePlayerMovementSpeedChangedByPickable;

	public delegate void PlayerCameraRotationHandler(float rotationY); 
	public event PlayerCameraRotationHandler OnSetPlayerCameraRotationY;
	private MenuManager _menuManager;
	private Camera _playerCamera;

	private Vector3 _playerWorldMovement;

	private Vector3 _playerMovement;

	private Vector3 _projection;
	private Vector3 _correctedMovement;
	private GameScenesManager _gameSceneManager;
	public bool IsAbleToChangeMovementType {  get; private set; }

	private bool _jumpWaitOnSlope = false; 

	public Transform PlayerTransform {  get; private set; }
	public Rigidbody PlayerRigidBody { get; private set; }

	private PlayerCameraStateTypes _currentPlayerCameraType;

	private Vector3 _playerPreviousFramePosition;
	public Vector3 PlayerPreviousFramePositionChange { get; private set; }

	private RaycastHit _hitInfo;

	public float PlayerCurrentMovementSpeed { get; private set; }
	public float PlayerDefaultMovementSpeed { get; private set; }
	public float PlayerRotationSpeed { get; private set; }

	public float PlayerSlidingSpeed { get; private set; }

	public float PlayerCurrentHeight { get; private set; }

	public bool IsPlayerJumping { get; private set; }
	public bool IsPlayerSliding { get; private set; }
	public bool IsPlayerGrounded { get; private set; }
	public bool IsPlayerCrouching { get; private set; }
	public bool IsPlayerAbleToStandUp { get; private set; }
	public bool IsPlayerFalling { get; private set; }

	public bool IsPlayerAbleToClimbLedge { get; private set; }
	public bool IsPlayerOnSlope { get; private set; }
	public bool IsPlayerLedgeClimbing { get; private set; }

	public float PlayerUpRayYPosition { get; private set; }
	public float PlayerDownRayYPosition { get; private set; } = 0.1f;
	private float _playerFloorDetectionRayCastLength;
	
	/*
	void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		
		Gizmos.DrawRay(transform.position + new Vector3(0, PlayerDownRayYPosition, 0), Vector3.down * 0.3f);
		Gizmos.DrawRay(transform.position + new Vector3(0, PlayerUpRayYPosition, 0), Vector3.up * 0.3f);

		Gizmos.DrawCube(transform.position + transform.up * 1.75f + transform.forward * 0.75f + transform.right * -0.4f, new Vector3(0.25f, 0.25f, 0.25f));
		Gizmos.DrawCube(transform.position + transform.up * 1.75f + transform.forward * 1.5f + transform.right * -0.4f, new Vector3(0.25f, 0.25f, 0.25f));
		Gizmos.DrawCube(transform.position + transform.up * 1.75f + transform.forward * 0.75f + transform.right * 0.4f, new Vector3(0.25f, 0.25f, 0.25f));
		Gizmos.DrawCube(transform.position + transform.up * 1.75f + transform.forward * 1.5f + transform.right * 0.4f, new Vector3(0.25f, 0.25f, 0.25f));

		Gizmos.DrawCube(transform.position + transform.forward * 1.1f + new Vector3(0, 3, 0), new Vector3(1.25f, 2.25f, 1.25f));

		Gizmos.DrawCube(transform.position + transform.forward * 1.1f + new Vector3(0, 2.5f, 0), new Vector3(1.25f, 1.25f, 1.25f));
		
	}
	*/

	public void Initialize(
		Bootstrap bootstrap,
		GameScenesManager gameSceneManager,
		MenuManager menuManager,
		PlayerBehaviourController playerBehaviour)
	{
		_menuManager = menuManager;
		_bootstrap = bootstrap;
		_gameSceneManager = gameSceneManager;
		_playerBehaviour = playerBehaviour;
		_playerCamera = Camera.main;

		PlayerRotationSpeed = 300f;

		PlayerTransform = GetComponent<Transform>();
		PlayerRigidBody = GetComponent<Rigidbody>();

		_playerPreviousFramePosition = transform.position;
		_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += () => SetPlayerPosition(new Vector3(102, -8, -111));

		IsAbleToChangeMovementType = true;

		PlayerDefaultMovementSpeed = 3f;
		PlayerCurrentMovementSpeed = PlayerDefaultMovementSpeed;

		PlayerSlidingSpeed = 7.5f;

		PlayerCurrentHeight = 1.75f;

		_playerFloorDetectionRayCastLength = 0.3f;

		Debug.Log("PlayerMovementController Initialized");
	}

	void Update()
	{
		if (!_bootstrap.IsBootstrapInitialized)
			return;

		//Debug.Log(PlayerMovementSpeed);

		IsPlayerGrounded = Physics.Raycast(transform.position + new Vector3(0, PlayerDownRayYPosition, 0), Vector3.down, out _hitInfo, _playerFloorDetectionRayCastLength);
		IsPlayerAbleToStandUp = !Physics.Raycast(transform.position + new Vector3(0, PlayerUpRayYPosition, 0), Vector3.up, out _hitInfo, 0.3f);
		IsPlayerFalling = (PlayerPreviousFramePositionChange.y < -0.01f && IsPlayerGrounded == false);

		if (!IsPlayerGrounded && !IsPlayerFalling)
		{
			IsPlayerJumping = true;
		}
		else
		{
			IsPlayerJumping = false;
		}

		bool isAllBoxesColliding;
		bool isBigRectangleClear;
		bool isSmallRectangleClear;

		if (
			Physics.OverlapBox(transform.position + transform.up * 1.75f + transform.forward * 0.75f + transform.right * -0.4f, new Vector3(0.25f, 0.25f, 0.25f) * 0.5f, Quaternion.identity).Length == 0 ||
			Physics.OverlapBox(transform.position + transform.up * 1.75f + transform.forward * 1.5f + transform.right * -0.4f, new Vector3(0.25f, 0.25f, 0.25f) * 0.5f, Quaternion.identity).Length == 0 ||
			Physics.OverlapBox(transform.position + transform.up * 1.75f + transform.forward * 0.75f + transform.right * 0.4f, new Vector3(0.25f, 0.25f, 0.25f) * 0.5f, Quaternion.identity).Length == 0 ||
			Physics.OverlapBox(transform.position + transform.up * 1.75f + transform.forward * 1.5f + transform.right * 0.4f, new Vector3(0.25f, 0.25f, 0.25f) * 0.5f, Quaternion.identity).Length == 0
			)
		{
			isAllBoxesColliding = false;
		}
		else isAllBoxesColliding = true;

		if (Physics.OverlapBox(transform.position + transform.forward * 1.1f + new Vector3(0, 3, 0), new Vector3(1.25f, 2.25f, 1.25f) * 0.5f, Quaternion.identity).Length > 0)
		{
			isBigRectangleClear = false;
		}
		else isBigRectangleClear = true;

		if (Physics.OverlapBox(transform.position + transform.forward * 1.1f + new Vector3(0, 2.5f, 0), new Vector3(1.25f, 1.25f, 1.25f) * 0.5f, Quaternion.identity).Length > 0)
		{
			isSmallRectangleClear = false;
		}
		else isSmallRectangleClear = true;

		if (isAllBoxesColliding && (isBigRectangleClear || isSmallRectangleClear) && !IsPlayerLedgeClimbing)
		{
			IsPlayerAbleToClimbLedge = true;
		}
		else
		{
			IsPlayerAbleToClimbLedge = false;
		}

		if (Physics.Raycast(transform.position + new Vector3(0, PlayerDownRayYPosition, 0), Vector3.down, out _hitInfo, 0.3f))
		{
			if (_hitInfo.normal != Vector3.up)
			{
				IsPlayerOnSlope = true;
			}
			else
			{
				IsPlayerOnSlope = false;
			}
		}

		if (IsPlayerGrounded == true && IsPlayerOnSlope == true)
		{
			PlayerRigidBody.useGravity = false;

			if (IsPlayerJumping || IsPlayerSliding)
			{
				
			}
			else PlayerRigidBody.linearVelocity = Vector3.zero;
		}
        else
        {
			PlayerRigidBody.useGravity = true;
		}

		if (IsPlayerOnSlope == true)
		{
			_correctedMovement = _playerMovement * PlayerCurrentMovementSpeed * Time.deltaTime;
			_projection = Vector3.Project(_correctedMovement, _hitInfo.normal);
			PlayerRigidBody.MovePosition(PlayerRigidBody.position + _correctedMovement - _projection);
		}
		else
		{
			PlayerRigidBody.MovePosition(PlayerRigidBody.position + _playerMovement * PlayerCurrentMovementSpeed * Time.deltaTime);
		}

		var PlayerMovementDirectionWithCamera = (_playerWorldMovement.z * _playerCamera.transform.forward + _playerWorldMovement.x * _playerCamera.transform.right);
		_playerMovement = new Vector3(PlayerMovementDirectionWithCamera.x, 0, PlayerMovementDirectionWithCamera.z);
		_playerMovement.Normalize();

		if (_playerBehaviour.IsPlayerArmed == false && (_playerMovement != Vector3.zero) && (_currentPlayerCameraType == PlayerCameraStateTypes.ThirdPerson))
		{
			Quaternion CharacterRotation = Quaternion.LookRotation(_playerMovement, Vector3.up);
			transform.rotation = Quaternion.RotateTowards(transform.rotation, CharacterRotation, PlayerRotationSpeed * Time.deltaTime);
		}
		else if (_playerBehaviour.IsPlayerArmed == true || (_currentPlayerCameraType == PlayerCameraStateTypes.FirstPerson))
		{
			Quaternion PlayerRotateWhereCameraIsLooking = Quaternion.Euler(transform.localEulerAngles.x, _playerCamera.transform.eulerAngles.y, transform.localEulerAngles.z);
			transform.rotation = Quaternion.RotateTowards(transform.rotation, PlayerRotateWhereCameraIsLooking, PlayerRotationSpeed * Time.deltaTime);
		}
	}

	public void ChangePlayerRayPosition(float up)
	{
		PlayerUpRayYPosition = up;
	}

	public void SetPlayerWorldMovement(Vector3 newMovement)
	{
		_playerWorldMovement = newMovement;
	}

	private void FixedUpdate()
	{
		PlayerPreviousFramePositionChange = transform.position - _playerPreviousFramePosition;
		_playerPreviousFramePosition = transform.position;
	}

	public float ChangePlayerMovementSpeed(float speedMultiplier, bool isChangedByStateMachine)
	{
		PlayerCurrentMovementSpeed = PlayerDefaultMovementSpeed * speedMultiplier;

		if (isChangedByStateMachine)
		{
			OnMovementSpeedChangedByStateMachine?.Invoke();
		}
		else
		{
			//Debug.Log(speedMultiplier);

			OnChangePlayerMovementSpeedChangedByPickable?.Invoke(speedMultiplier);
		}

		return PlayerCurrentMovementSpeed;
	}

	public void ChangePlayerRotationSpeed(float speed)
	{
		PlayerRotationSpeed = speed;
	}

	public void StopPlayerRigidBodyVelocity()
	{
		PlayerRigidBody.angularVelocity = Vector3.zero;
	}

	public void SetPlayerFloorDetectionRayCastLengthToDefault()
	{
		_playerFloorDetectionRayCastLength = 0.3f;
	}

	public void SetPlayerFloorDetectionRayCastLengthToZero()
	{
		_playerFloorDetectionRayCastLength = 0.1f;

		StartCoroutine(SetPlayerFloorDetectionRayCastLengthToZeroCoroutine());
	}

	private IEnumerator SetPlayerFloorDetectionRayCastLengthToZeroCoroutine()
	{
		_playerFloorDetectionRayCastLength = 0.0f;
		yield return new WaitForSeconds(0.15f);

		_playerFloorDetectionRayCastLength = 0.3f;

		yield return null;
	}

	IEnumerator PlayerSlidingCourutine()
	{
		IsPlayerSliding = true;

		if (IsPlayerOnSlope)
		{
			Vector3 horizontalPlaneNormal = Vector3.ProjectOnPlane(_playerMovement, _hitInfo.normal);

			Vector3 slopeCorrection = Vector3.Project(horizontalPlaneNormal, _hitInfo.normal);

			Vector3 finalMovementDir = (horizontalPlaneNormal + slopeCorrection).normalized;

			PlayerRigidBody.AddForce(finalMovementDir * PlayerSlidingSpeed / 1.75f, ForceMode.Impulse);
		}
		else
		{
			PlayerRigidBody.AddForce(_playerMovement * PlayerSlidingSpeed, ForceMode.Impulse);
		}

		yield return new WaitForSeconds(1f);

		PlayerRigidBody.AddForce(Vector3.zero, ForceMode.Acceleration);
		PlayerRigidBody.linearVelocity = Vector3.zero;
		PlayerRigidBody.angularVelocity = Vector3.zero;
		PlayerRigidBody.MovePosition(PlayerRigidBody.transform.position);

		OnSendSignalToPlayerMovementStateMachine?.Invoke(PlayerMovementStateTypes.PlayerIdleCrouhcing);
		IsPlayerSliding = false;
	}

	public void StartPlayerSliding()
	{
		StartCoroutine(PlayerSlidingCourutine());
	}

	IEnumerator PlayerLedgeClimbingCourutine()
	{
		IsPlayerLedgeClimbing = true;
		bool Big;

		if (Physics.OverlapBox(transform.position + transform.forward * 1.1f + new Vector3(0, 3, 0), new Vector3(1.25f, 2.25f, 1.25f) * 0.5f, Quaternion.identity).Length > 0)
		{
			Big = false;
		}
		else Big = true;

		PlayerRigidBody.AddForce(transform.up * 7f, ForceMode.Impulse);

		yield return new WaitForSeconds(0.3f);

		PlayerRigidBody.AddForce(Vector3.zero, ForceMode.Acceleration);
		PlayerRigidBody.linearVelocity = Vector3.zero;
		PlayerRigidBody.angularVelocity = Vector3.zero;
		PlayerRigidBody.MovePosition(PlayerRigidBody.transform.position);

		PlayerRigidBody.AddForce(transform.forward * 5f, ForceMode.Impulse);

		yield return new WaitForSeconds(0.2f);
		
		PlayerRigidBody.AddForce(Vector3.zero, ForceMode.Acceleration);
		PlayerRigidBody.linearVelocity = Vector3.zero;
		PlayerRigidBody.angularVelocity = Vector3.zero;
		PlayerRigidBody.MovePosition(PlayerRigidBody.transform.position);

		if (Big == true)
		{
			ChangePlayerRayPosition(1.9f);
			OnSendSignalToPlayerMovementStateMachine?.Invoke(PlayerMovementStateTypes.PlayerIdleStanding);
		}
		else
		{
			OnSendSignalToPlayerMovementStateMachine?.Invoke(PlayerMovementStateTypes.PlayerIdleCrouhcing);
		}

		IsPlayerLedgeClimbing = false;
	}

	public void StartPlayerVaulting()
	{

	}

	public void StartPlayerLedgeClimbing()
	{
		StartCoroutine(PlayerLedgeClimbingCourutine());
	}

	public IEnumerator DisablePlayerMovementDuringLegKickAttack()
	{
		_playerWorldMovement.z = 0;
		_playerWorldMovement.x = 0;

		IsAbleToChangeMovementType = false;

		yield return new WaitForSeconds(0.9f);
		IsAbleToChangeMovementType = true;
	}
	
	public bool JumpingStateWait()
	{
		StartCoroutine(JumpStateWaitCoroutine());
		return _jumpWaitOnSlope;

	}

	public void StopJumpingStateWait()
	{
		StopCoroutine(JumpStateWaitCoroutine());
		_jumpWaitOnSlope = false;
	}

	public IEnumerator JumpStateWaitCoroutine()
	{
		yield return new WaitForSeconds(0.5f);
		_jumpWaitOnSlope = true; 
	}

	public void SetPlayerRotationY(float rotationY)
	{
		transform.localRotation = Quaternion.Euler(0f, rotationY, 0f);
		OnSetPlayerCameraRotationY?.Invoke(rotationY);
	}

	public void GiveCurrentPlayerCameraType(PlayerCameraStateTypes cameraType)
	{
		_currentPlayerCameraType = cameraType;
	}
	public void SetPlayerPosition(Vector3 position)
	{
		transform.localPosition = position;
	}

	public void RotatePlayerTowardsNPC(GameObject NPC)
	{
		StartCoroutine(RotatePlayerTowardsNPCcoroutine(NPC));
	}

	private IEnumerator RotatePlayerTowardsNPCcoroutine(GameObject NPC)
	{
		yield return null;

		Quaternion endRotation = Quaternion.identity;

		while (true)
		{
			if (!_menuManager.IsPauseMenuOpened)
			{
				float rotationSpeed = 160f;
				Vector3 direction = NPC.transform.localPosition - transform.localPosition;
				float desiredYAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
				Quaternion startRotation = transform.localRotation;
				endRotation = Quaternion.Euler(0, desiredYAngle, 0);

				float angleDiff = Quaternion.Angle(transform.localRotation, endRotation);
				if (angleDiff < 0.1f)
				{
					break;
				}
				float step = rotationSpeed * Time.unscaledDeltaTime;
				transform.localRotation = Quaternion.RotateTowards(transform.localRotation, endRotation, step);
			}
			yield return null;
		}

		transform.localRotation = endRotation;
	}

	public IEnumerator SaveJsonData(JsonSavefileData data)
	{
		data.PlayerMovement.PlayerPosition = new Vector3(
			Mathf.Round(PlayerTransform.position.x * 100f) / 100f,
			Mathf.Round(PlayerTransform.position.y * 100f) / 100f,
			Mathf.Round(PlayerTransform.position.z * 100f) / 100f);

		data.PlayerMovement.PlayerRotation = new Quaternion(
			Mathf.Round(PlayerTransform.rotation.x * 100f) / 100f,
			Mathf.Round(PlayerTransform.rotation.y * 100f) / 100f,
			Mathf.Round(PlayerTransform.rotation.z * 100f) / 100f,
			Mathf.Round(PlayerTransform.rotation.w * 100f) / 100f);

		yield return null;
	}

	public IEnumerator LoadJsonData(JsonSavefileData data)
	{
		PlayerTransform.position = data.PlayerMovement.PlayerPosition;
		PlayerTransform.rotation = data.PlayerMovement.PlayerRotation;

		yield return null;
	}
}