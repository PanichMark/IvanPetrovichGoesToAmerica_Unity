using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

public class InputKeyboard : IInputDevice
{
	private readonly Dictionary<InputControls, KeyCode> _initialKeyboardKeyBindings;

	private GameController _gameController;

	private float _lastTimeSinceKeyHideWeaponWasHeld;
	private float _lastTimeSinceKeySkipCutsceneWasHeld;

	private float _timeToHoldKeyHideWeapon = 0.5f;
	public float TimeToHoldKeySkipCutscene { get; private set; } = 1;

	private bool _isKeyInteractBeingHeld;
	private bool _isKeySkipCutsceneBeingHeld;

	private bool _isRightHandWeaponWheelOpened;
	private bool _isLeftHandWeaponWheelOpened;

	private KeyCode _keyPauseMenu;
	private KeyCode _keyJournalMenu = KeyCode.Tab;

	public InputKeyboard(GameController gameController, KeyCode keyPauseMenu)
	{
		_gameController = gameController;
		_keyPauseMenu = keyPauseMenu;
		_initialKeyboardKeyBindings = new Dictionary<InputControls, KeyCode>(_keyboardKeyBindings);

		Debug.Log("InputKeyboard Initialized");
	}

	private Dictionary<InputControls, KeyCode> _keyboardKeyBindings = new Dictionary<InputControls, KeyCode>()
	{
		{ InputControls.MoveForward, KeyCode.W },
		{ InputControls.MoveBackward, KeyCode.S },
		{ InputControls.MoveRight, KeyCode.D },
		{ InputControls.MoveLeft, KeyCode.A },
		{ InputControls.Run, KeyCode.LeftShift },
		{ InputControls.Jump, KeyCode.Space },
		{ InputControls.Crouch, KeyCode.LeftControl },
		{ InputControls.Interact, KeyCode.F },
		{ InputControls.ChangeCameraView, KeyCode.V },
		{ InputControls.ChangeCameraShoulder, KeyCode.C },
		{ InputControls.WeaponWheelRightHand, KeyCode.E },
		{ InputControls.WeaponWheelLeftHand, KeyCode.Q },
		{ InputControls.WeaponAttackRightHand, KeyCode.Mouse1 },
		{ InputControls.WeaponAttackLeftHand, KeyCode.Mouse0 },
		{ InputControls.WeaponReload, KeyCode.R },
		{ InputControls.LegKick, KeyCode.Mouse2 }
	};

	public IReadOnlyDictionary<InputControls, KeyCode> CurrentKeyboardKeyBindings
	{
		get
		{
			return new ReadOnlyDictionary<InputControls, KeyCode>(_keyboardKeyBindings);
		}
	}

	public IReadOnlyDictionary<InputControls, KeyCode> GetDefaultKeyBindings()
	{
		var copyOfInitialBindings = new Dictionary<InputControls, KeyCode>(_initialKeyboardKeyBindings);
		return new ReadOnlyDictionary<InputControls, KeyCode>(copyOfInitialBindings);
	}

	public IEnumerable<(InputControls action, KeyCode key)> GetCurrentKeyBindings()
	{
		return _keyboardKeyBindings.Select(kvp => (kvp.Key, kvp.Value));
	}

	public void RebindKey(InputControls actionName, KeyCode newKey)
	{
		if (!_keyboardKeyBindings.ContainsKey(actionName))
			Debug.LogError($"Нет такого действия '{actionName}'.");
		else
			_keyboardKeyBindings[actionName] = newKey;
	}

	public bool GetKeyPauseMenu()
	{
		if (Input.GetKeyDown(_keyPauseMenu) && _gameController.IsPauseMenuAvailable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyJournalMenu()
	{
		//if (Input.GetKeyDown(_keyJournalMenu) && _gameController.IsPauseMenuAvailable)
		if (Input.GetKeyDown(_keyJournalMenu))
		{
		return true;
		}
		else return false;
	}

	public bool GetKeyUp()
	{
		if (Input.GetKey(_keyboardKeyBindings[InputControls.MoveForward]) &&
			Input.GetKey(_keyboardKeyBindings[InputControls.MoveBackward]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove)
		{
			return false;
		}
		else if (Input.GetKey(_keyboardKeyBindings[InputControls.MoveForward]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyDown()
	{
		if (Input.GetKey(_keyboardKeyBindings[InputControls.MoveForward]) &&
			Input.GetKey(_keyboardKeyBindings[InputControls.MoveBackward]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove)
		{
			return false;
		}
		else if (Input.GetKey(_keyboardKeyBindings[InputControls.MoveBackward]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyRight()
	{
		if (Input.GetKey(_keyboardKeyBindings[InputControls.MoveRight]) &&
			Input.GetKey(_keyboardKeyBindings[InputControls.MoveLeft]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove)
		{
			return false;
		}
		else if (Input.GetKey(_keyboardKeyBindings[InputControls.MoveRight]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyLeft()
	{
		if (Input.GetKey(_keyboardKeyBindings[InputControls.MoveRight]) &&
			Input.GetKey(_keyboardKeyBindings[InputControls.MoveLeft]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove)
		{
			return false;
		}
		else if (Input.GetKey(_keyboardKeyBindings[InputControls.MoveLeft]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyChangeCameraView()
	{
		if (Input.GetKeyDown(_keyboardKeyBindings[InputControls.ChangeCameraView]) && _gameController.IsPlayerControllable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyChangeCameraShoulder()
	{
		if (Input.GetKeyDown(_keyboardKeyBindings[InputControls.ChangeCameraShoulder]) && _gameController.IsPlayerControllable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyHideWeapons()
	{
		if (!_isKeyInteractBeingHeld)
		{
			if (Input.GetKeyDown(_keyboardKeyBindings[InputControls.Interact]) && _gameController.IsPlayerControllable)
			{
				_lastTimeSinceKeyHideWeaponWasHeld = Time.time;
			
				_isKeyInteractBeingHeld = true;
			}
		}
		else if (Input.GetKeyUp(_keyboardKeyBindings[InputControls.Interact]) && _gameController.IsPlayerControllable) 
		{
			_isKeyInteractBeingHeld = false;
		}
		else if (_isKeyInteractBeingHeld && Time.time >= _lastTimeSinceKeyHideWeaponWasHeld + _timeToHoldKeyHideWeapon)
		{
			_isKeyInteractBeingHeld = false;
		
			return true;
		}
		return false;
	}

	public bool GetKeyReload()
	{
		if (Input.GetKeyDown(_keyboardKeyBindings[InputControls.WeaponReload]) && _gameController.IsPlayerControllable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyRun()
	{
		if (Input.GetKey(_keyboardKeyBindings[InputControls.Run]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove && !_gameController.IsPlayerMovementRestrictedByCarryingNonThrowable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyJump()
	{
		if (Input.GetKeyDown(_keyboardKeyBindings[InputControls.Jump]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove && !_gameController.IsPlayerMovementRestrictedByCarryingNonThrowable && _gameController.IsPlayerAbleToRunAndJump)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyJumpBeingHeld()
	{
		if (Input.GetKey(_keyboardKeyBindings[InputControls.Jump]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove && !_gameController.IsPlayerMovementRestrictedByCarryingNonThrowable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyCrouch()
	{
		if (Input.GetKeyDown(_keyboardKeyBindings[InputControls.Crouch]) && _gameController.IsPlayerControllable && _gameController.IsPlayerAbleToMove)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyLegKick()
	{
		if (Input.GetKeyDown(_keyboardKeyBindings[InputControls.LegKick]) && _gameController.IsPlayerControllable && !_gameController.IsPlayerMovementRestrictedByCarryingNonThrowable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyInteract()
	{
		if (_isKeyInteractBeingHeld && Time.time > _lastTimeSinceKeyHideWeaponWasHeld + 0.01f)
		{
			return false; 
		}

		if (Input.GetKeyDown(_keyboardKeyBindings[InputControls.Interact]) && _gameController.IsPlayerControllable)
		{
			_isKeyInteractBeingHeld = false;
			return true;
		}
		return false;
	}


	public bool GetKeyRightHandWeaponWheel()
	{
		if (Input.GetKey(_keyboardKeyBindings[InputControls.WeaponWheelRightHand]) && !_isLeftHandWeaponWheelOpened && _gameController.IsPlayerControllable)
		{
			_isRightHandWeaponWheelOpened = true;
			
			return true;
		}
		else
		{
			_isRightHandWeaponWheelOpened = false;
			return false;
		}
	}


	public bool GetKeyLeftHandWeaponWheel()
	{
		if (Input.GetKey(_keyboardKeyBindings[InputControls.WeaponWheelLeftHand]) && !_isRightHandWeaponWheelOpened && _gameController.IsPlayerControllable)
		{
			_isLeftHandWeaponWheelOpened = true;
			
			return true;
		}
		else
		{
			_isLeftHandWeaponWheelOpened = false;
			return false;
		}
	}

	public bool GetKeyRightHandWeaponAttack()
	{
		if (Input.GetKeyDown(_keyboardKeyBindings[InputControls.WeaponAttackRightHand]) && _gameController.IsPlayerControllable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyLeftHandWeaponAttack()
	{
		if (Input.GetKeyDown(_keyboardKeyBindings[InputControls.WeaponAttackLeftHand]) && _gameController.IsPlayerControllable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyRightHandWeaponAttackReleased()
	{
		if (Input.GetKeyUp(_keyboardKeyBindings[InputControls.WeaponAttackRightHand]) && _gameController.IsPlayerControllable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeyLeftHandWeaponAttackReleased()
	{
		if (Input.GetKeyUp(_keyboardKeyBindings[InputControls.WeaponAttackLeftHand]) && _gameController.IsPlayerControllable)
		{
			return true;
		}
		else return false;
	}

	public bool GetKeySkipCutscene()
	{
		if (!_isKeySkipCutsceneBeingHeld)
		{
			if (Input.GetKeyDown(KeyCode.Space))
			{
				_lastTimeSinceKeySkipCutsceneWasHeld = Time.unscaledTime;
	
				_isKeySkipCutsceneBeingHeld = true;
			}
		}
		else if (Input.GetKeyUp(KeyCode.Space)) 
		{
			_isKeySkipCutsceneBeingHeld = false;
			
		}
		else if (_isKeySkipCutsceneBeingHeld && Time.unscaledTime >= _lastTimeSinceKeySkipCutsceneWasHeld + TimeToHoldKeySkipCutscene)
		{
			_isKeySkipCutsceneBeingHeld = false;
		
			return true;
		}
		return false;
	}

	public float GetCurrentSkipCutsceneHoldDuration()
	{
		if (!_isKeySkipCutsceneBeingHeld)
		{
			return 0f;
		}

		return Time.unscaledTime - _lastTimeSinceKeySkipCutsceneWasHeld;
	}

	public string GetNameOfKey(InputControls actionName)
	{
		if (_keyboardKeyBindings.TryGetValue(actionName, out KeyCode key))
		{
			return key.ToString();
		}

		Debug.LogWarning($"[InputKeyboard] Не найдено действие '{actionName}' для получения имени клавиши.");
		return "?";
	}

	public float CameraAxisX()
	{
		if (_gameController.IsPlayerControllable)
		{
			return Input.GetAxis("Mouse X");
		}
		else
		{
			return 0;
		}
	}

	public float CameraAxisY()
	{
		if (_gameController.IsPlayerControllable)
		{
			return Input.GetAxis("Mouse Y");
		}
		else
		{
			return 0;
		}
	}

	public float CameraScroll()
	{
		if (_gameController.IsPlayerControllable)
		{
			return Input.mouseScrollDelta.y;
		}
		else
		{
			return 0;
		}
	}
}