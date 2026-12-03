using UnityEngine;
using System.Collections;

public class PlayerCameraController : MonoBehaviour, IJsonSaveLoad
{
	private Bootstrap _bootstrap;
	private GameController _gameController;
	private IInputDevice _inputDevice;
	private MenuManager _menuManager;
	private PlayerMovementController _movementController;
	private PlayerColliderController _playerCollider;
	private GameObject _player;
	private GameObject _playerCamera;
	private float _mouseSensitivityMultiplierX;
	private float _mouseSensitivityMultiplierY;
	private bool _isCameraFirstPerson;
	private Camera _mainCamera;
	private Vector2 _mouseRotation;
	private float _mouseScrollWheel;
	private RaycastHit _hit;
	private float _currentFOV;
	private MenuPauseSubmenuSettingsSectionGeneralController _pauseSubMenuSettingsSectionGeneralController;
	MenuPauseSubmenuSettingsSectionControlsController _pauseSubMenuSettingsSectionControlsController;
	private Coroutine _activeRecoilCoroutineSingle;
	private Vector2 _recoilStartRotationSingle;
	private Coroutine _activeAutoRecoilCoroutine;
	private Vector3 _postDialogueCameraPosition;
	private Quaternion _postDialogueCameraRotation;
	private int _layersForCameraColliderToIgnore;
	public bool IsAbleToZoomCameraOut { get; private set; } = true;
	private GameScenesManager _gameScenesManager;
	public float PlayerCameraDistanceX { get; private set; }
	public float PlayerCameraDistanceY { get; private set; }
	public float PlayerCameraDistanceZ { get; private set; }

	public float CameraRotationLimit { get; private set; } = 70f;

	public PlayerCameraStateTypes PreviousPlayerCameraGameplayType { get; private set; }

	private bool _isCameraShoulderRight= true;

	private bool _canReturn = false;     
	private float _startTransitionTime; 
	public float TransitionDelay { get; private set; } = 0.5f;

	public void Initialize(
		Bootstrap bootstrap,
		GameController gameController,
		IInputDevice inputDevice,
		GameScenesManager gameScenesManager,
		MenuManager menuManager,
		MenuPauseSubmenuSettingsSectionGeneralController pauseSubMenuSettingsSectionGeneralController,
		MenuPauseSubmenuSettingsSectionControlsController pauseSubMenuSettingsSectionControlsController,
		PlayerMovementController movementController,
		PlayerColliderController playerCollider,
		GameObject playerModel,
		GameObject playerCamera)
	{
		_gameScenesManager = gameScenesManager;
		_bootstrap = bootstrap;
		_gameController = gameController;
		_inputDevice = inputDevice;
		_menuManager = menuManager;
		_pauseSubMenuSettingsSectionGeneralController = pauseSubMenuSettingsSectionGeneralController;
		_pauseSubMenuSettingsSectionControlsController = pauseSubMenuSettingsSectionControlsController;
		_movementController = movementController;
		_playerCollider = playerCollider;
		_player = playerModel;
		_playerCamera = playerCamera;
		PlayerCameraDistanceX = -0.85f;
		PlayerCameraDistanceY = -1.75f;
		PlayerCameraDistanceZ = 3.25f;
		_mainCamera = _playerCamera.GetComponent<Camera>();

		_layersForCameraColliderToIgnore = ~LayerMask.GetMask("Player", "InvisibleWall", "HitboxBody_Organism", "HitboxBody_Robot", "HitboxHead_Organism", "HitboxHead_Robot");

		_pauseSubMenuSettingsSectionGeneralController.OnCameraFOVchanged += SetCameraFOV;
		_pauseSubMenuSettingsSectionGeneralController.OnSaveCameraSettingsData += SendCameraFOV;

		_pauseSubMenuSettingsSectionControlsController.OnMouseSensitivityXchanged += ChangeMouseSensitivityMultiplierX;
		_pauseSubMenuSettingsSectionControlsController.OnMouseSensitivityYchanged += ChangeMouseSensitivityMultiplierY;

		_movementController.OnSetPlayerCameraRotationY += SetCameraRotationY;

		_gameController.OnDeactivateMainMenuEndGameTitlesActive += () =>
		{
			SendCameraFOV();
			//Debug.Log(_currentFOV);
			_pauseSubMenuSettingsSectionGeneralController.SetCameraFOV(_currentFOV);
		};
		_gameController.OnActivateMainMenuEndGameTitlesActive += SendCameraFOV;

		Debug.Log("PlayerCameraController Initialized");
	}

	void Update()
	{
		if (!_bootstrap.IsBootstrapInitialized)
		{
			return;
		}

	
		//Debug.Log(_mouseSensitivityMultiplierX);
		//Debug.Log(_mouseSensitivityMultiplierY);

		if (_mouseScrollWheel < 0 && IsAbleToZoomCameraOut == true && !_isCameraFirstPerson)
		{
			if (PlayerCameraDistanceY > -1.99f)
			{
				PlayerCameraDistanceY -= 0.05f;
			}
			if (PlayerCameraDistanceZ < 4.99f)
			{
				PlayerCameraDistanceZ += 0.35f;
			}
		}
		if (_mouseScrollWheel > 0 && !_isCameraFirstPerson)
		{
			if (PlayerCameraDistanceY < -1.51f)
			{
				PlayerCameraDistanceY += 0.05f;
			}
			if (PlayerCameraDistanceZ > 1.51f)
			{
				PlayerCameraDistanceZ -= 0.35f;
			}
		}

		if (_inputDevice.GetKeyChangeCameraShoulder() && !_isCameraFirstPerson)
		{
			_isCameraShoulderRight = !_isCameraShoulderRight;
		}

		if (_isCameraShoulderRight == true)
		{
			PlayerCameraDistanceX = Mathf.Lerp(PlayerCameraDistanceX, -0.85f, Time.deltaTime * 4);
		}
		else
		{
			PlayerCameraDistanceX = Mathf.Lerp(PlayerCameraDistanceX, 0.85f, Time.deltaTime * 4);
		}

		if (_playerCollider != null)
		{
			if (Physics.Linecast(_playerCollider.transform.position, transform.position, out _hit, _layersForCameraColliderToIgnore))
			{
				if (!_canReturn)
				{
					_canReturn = true;
					_startTransitionTime = Time.time;
				}
				else
				{
					if (Time.time - _startTransitionTime >= TransitionDelay)
					{
						if (PlayerCameraDistanceZ >= 0.75f)
						{
							PlayerCameraDistanceZ = Mathf.Lerp(PlayerCameraDistanceZ, _hit.distance, Time.deltaTime * 4f);
							IsAbleToZoomCameraOut = false;
						}
					}
				}
			}
			else
			{
				if (PlayerCameraDistanceZ <= 5f)
				{
					IsAbleToZoomCameraOut = true;
				}

				_canReturn = false; 
			}
		}

		//Debug.Log(PlayerCameraDistanceY);
		//Debug.Log(transform.position.y);
		//Debug.Log(_isCameraFirstPerson);
	}

	public void SetCameraToFirstPerson()
	{
		_isCameraFirstPerson = true;

		PreviousPlayerCameraGameplayType = PlayerCameraStateTypes.FirstPerson;
	}

	public void SetCameraToThirdPerson()
	{
		_isCameraFirstPerson = false;

		PreviousPlayerCameraGameplayType = PlayerCameraStateTypes.ThirdPerson;
	}

	private void FixedUpdate()
	{

		if (_mouseRotation.y >= 360)
		{
			_mouseRotation.y = 0;
		}
		if (_mouseRotation.y <= -360)
		{
			_mouseRotation.y = 0;
		}
		
		//Debug.Log(_mouseRotation.x);
	}

	public void CameraStanding()
	{
		transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z);
	}

	public void CameraCrouching()
	{
		transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y - 0.4f, transform.localPosition.z);
	}

	public void FirstPersonCameraTransform()
	{
		transform.localPosition = _player.transform.localPosition + Quaternion.Euler(0, _mouseRotation.x, 0) *
		new Vector3(0, _movementController.PlayerCurrentHeight - 0.13f, 0.1f);
	}

	public void ThirdPersonCameraTransform()
	{
		transform.localPosition = _player.transform.localPosition - Quaternion.Euler(-_mouseRotation.y, _mouseRotation.x, 0) *
		new Vector3(PlayerCameraDistanceX, PlayerCameraDistanceY, PlayerCameraDistanceZ);
	}

	public void SetCameraMainMenuPosition(Vector3 position)
	{
		transform.localPosition = position;
	}

	public void SetCameraMainMenuRotation(Quaternion rotation)
	{
		transform.localRotation = rotation;
		//Debug.Log(transform.rotation);
	}

	public void SetCameraRotationY(float rotationY)
	{
		_mouseRotation.x = rotationY;
		_mouseRotation.y = 0;
	}

	private void ChangeMouseSensitivityMultiplierX(float newMouseSensitivityX)
	{
		_mouseSensitivityMultiplierX = newMouseSensitivityX;	
	}

	private void ChangeMouseSensitivityMultiplierY(float newMouseSensitivityY)
	{
		_mouseSensitivityMultiplierY = newMouseSensitivityY;
	}

	public void RotateCamera()
	{
		if (!_menuManager.IsAnyMenuOpened && _gameScenesManager.IsLoadingAnyScene == false)
		{
			_mouseRotation.y += _inputDevice.CameraAxisY() * _mouseSensitivityMultiplierY;

			if (_gameController.IsPlayerAbleToRotate)
			{
				_mouseRotation.x += _inputDevice.CameraAxisX() * _mouseSensitivityMultiplierX;
			}

			while (_mouseRotation.x < 0f)
			{
				_mouseRotation.x += 360f;
			}
			while (_mouseRotation.x >= 360f)
			{
				_mouseRotation.x -= 360f;
			}

			_mouseRotation.y = Mathf.Clamp(_mouseRotation.y, CameraRotationLimit * -1, CameraRotationLimit);
			_mouseScrollWheel = _inputDevice.CameraScroll();

			transform.rotation = Quaternion.Euler(-_mouseRotation.y, _mouseRotation.x, 0);
		}
	}

	public void ApplyWeaponRecoilSingle(int UpForce, float UpForceDuration, float DownForceDuration)
	{
		if (_activeRecoilCoroutineSingle != null)
		{
			StopCoroutine(_activeRecoilCoroutineSingle);
		}
		_recoilStartRotationSingle = _mouseRotation;
		_activeRecoilCoroutineSingle = StartCoroutine(WeaponRecoilSingle(UpForce, UpForceDuration, DownForceDuration));
	}

	private IEnumerator WeaponRecoilSingle(int UpForce, float UpForceDuration, float DownForceDuration)
	{
		float startY = _recoilStartRotationSingle.y;
		float targetUp = startY + UpForce;

		float timeElapsed = 0f;
		while (timeElapsed < UpForceDuration)
		{
			if (Vector2.Distance(_mouseRotation, _recoilStartRotationSingle) > 25f)
			{
				_activeRecoilCoroutineSingle = null;
				//StopCoroutine(SawedOffShotgunRecoil());
				yield break;
			}

			_mouseRotation.y = Mathf.Lerp(startY, targetUp, timeElapsed / UpForceDuration);
			timeElapsed += Time.deltaTime;
			yield return null;
		}
		_mouseRotation.y = targetUp;

		timeElapsed = 0f;
		while (timeElapsed < DownForceDuration)
		{
			if (Vector2.Distance(_mouseRotation, _recoilStartRotationSingle) > 25f)
			{
				_activeRecoilCoroutineSingle = null;
				//StopCoroutine(SawedOffShotgunRecoil());
				yield break;
			}

			_mouseRotation.y = Mathf.Lerp(targetUp, startY, timeElapsed / DownForceDuration);
			timeElapsed += Time.deltaTime;
			yield return null;
		}

		_mouseRotation.y = startY;
		_activeRecoilCoroutineSingle = null;
	}

	public void ApplyWeaponRecoilAuto()
	{
		if (_activeAutoRecoilCoroutine != null)
		{
			StopCoroutine(_activeAutoRecoilCoroutine);
		}
		_activeAutoRecoilCoroutine = StartCoroutine(WeaponRecoilAutoRoutine());
	}

	private IEnumerator WeaponRecoilAutoRoutine()
	{
		while (true)
		{
			float verticalRecoil = Random.Range(0.5f, 2f);

			float horizontalRecoil;
			if (Random.value < 0.5f)
			{
				horizontalRecoil = -Random.Range(0.5f, 1.5f);
			}
			else
			{
				horizontalRecoil = Random.Range(0.5f, 1.5f);
			}

			float timeElapsed = 0f;
			float duration = 0.05f;
			Vector2 startRotation = _mouseRotation;
			Vector2 targetRotation = _mouseRotation + new Vector2(horizontalRecoil, verticalRecoil);

			while (timeElapsed < duration)
			{
				_mouseRotation = Vector2.Lerp(startRotation, targetRotation, timeElapsed / duration);
				timeElapsed += Time.deltaTime;
				yield return null;
			}

			_mouseRotation = targetRotation;

			yield return new WaitForSeconds(Random.Range(0.1f, 0.3f));

			yield break;
		}
	}

	public void SetPostDialogueCameraTransform()
	{
		transform.position = new Vector3(_postDialogueCameraPosition.x, _postDialogueCameraPosition.y, _postDialogueCameraPosition.z);
    
		transform.rotation = _postDialogueCameraRotation;

		Vector3 euler = transform.rotation.eulerAngles;
    
		float pitch = euler.x > 180f ? euler.x - 360f : euler.x;
		float yaw = euler.y > 180f ? euler.y - 360f : euler.y;

		_mouseRotation.x = yaw;
		_mouseRotation.y = -pitch; 
	}

	public void RotateCameraTowardsNPC(GameObject NPC)
	{
		StartCoroutine(RotateCameraTowardsPlayerCoroutine(NPC));
	}

	private IEnumerator RotateCameraTowardsPlayerCoroutine(GameObject NPC)
	{
		float rotationSpeed = 160f;

		yield return null;

		Quaternion endRotation = Quaternion.identity;

		while (true)
		{
			if (!_menuManager.IsPauseMenuOpened)
			{
				Vector3 direction = NPC.transform.localPosition - transform.localPosition + new Vector3(0, 1.65f, 0);

				endRotation = Quaternion.LookRotation(direction);

				float angleDiff = Quaternion.Angle(transform.rotation, endRotation);
				if (angleDiff < 0.1f)
				{
					break;
				}
				float step = rotationSpeed * Time.unscaledDeltaTime;
				transform.localRotation = Quaternion.RotateTowards(transform.rotation, endRotation, step);
			}
			yield return null;
		}

		transform.localRotation = endRotation;

		_postDialogueCameraPosition = transform.localPosition;
		_postDialogueCameraRotation = endRotation;
	}

	private void SetCameraFOV(float newFov, float MIN_FOV_VALUE, float MAX_FOV_VALUE)
	{
		_mainCamera.fieldOfView = Mathf.Clamp(newFov, MIN_FOV_VALUE, MAX_FOV_VALUE);

		_currentFOV = _pauseSubMenuSettingsSectionGeneralController.CurrentValueCameraFOV;
	}

	private void SendCameraFOV()
	{
		_pauseSubMenuSettingsSectionGeneralController.GetCameraCurrentFOV(_currentFOV);
	}

	public IEnumerator SaveJsonData(JsonSavefile data)
	{
		data.PlayerCamera.PLayerCameraDistanceY = Mathf.Round(PlayerCameraDistanceY * 100f) / 100f;
		data.PlayerCamera.PlayerCameraDistanceZ = Mathf.Round(PlayerCameraDistanceZ * 100f) / 100f;

		Quaternion tempRotation = new Quaternion(-_mouseRotation.x, _mouseRotation.y, 0, 0);
		data.PlayerCamera.PlayerCameraRotation = new Quaternion(
			Mathf.Round(tempRotation.x * 100f) / 100f,
			Mathf.Round(tempRotation.y * 100f) / 100f,
			Mathf.Round(tempRotation.z * 100f) / 100f,
			Mathf.Round(tempRotation.w * 100f) / 100f);

		data.PlayerCamera.IsPlayerCameraShoulderRight = _isCameraShoulderRight;

		yield return null;
	}

	public IEnumerator LoadJsonData(JsonSavefile data)
	{
		PlayerCameraDistanceY = data.PlayerCamera.PLayerCameraDistanceY;
		PlayerCameraDistanceZ = data.PlayerCamera.PlayerCameraDistanceZ;
		_mouseRotation.x = -data.PlayerCamera.PlayerCameraRotation.x;
		_mouseRotation.y = data.PlayerCamera.PlayerCameraRotation.y;
		_isCameraShoulderRight = data.PlayerCamera.IsPlayerCameraShoulderRight;

		yield return null;
	}
}