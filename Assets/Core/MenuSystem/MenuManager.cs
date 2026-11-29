using System.Collections.Generic;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
	private Bootstrap _bootstrap;

	public delegate void MenuEventHandler();
	public event MenuEventHandler OnOpenPauseMenu;
	public event MenuEventHandler OnClosePauseMenu;
	public event MenuEventHandler OnOpenJournalMenu;
	public event MenuEventHandler OnCloseJournalMenu;
	public event MenuEventHandler OnOpenWeaponWheelMenu;
	public event MenuEventHandler OnCloseWeaponWheelMenu;
	public event MenuEventHandler OnOpenInteractionHUD;
	public event MenuEventHandler OnCloseInteractionHUD;
	public event MenuEventHandler OnOpenInteractionMenu;
	public event MenuEventHandler OnCloseInteractionMenu;
	public event MenuEventHandler OnOpenDialogueMenu;
	public event MenuEventHandler OnCloseDialogueMenu;
	public event MenuEventHandler OnOpenCutsceneMenu;
	public event MenuEventHandler OnCloseCutsceneMenu;
	public event MenuEventHandler OnClosePauseMenuDuringOpenedDialogueMenu;
	public event MenuEventHandler OnClosePauseMenuDuringOpenedCutsceneMenu;
	public event MenuEventHandler OnOpenAnyMenu;
	public event MenuEventHandler OnCloseAnyMenu;
	public event MenuEventHandler OnOpenMenuBackground;
	public event MenuEventHandler OnCloseMenuBackground;
	public event MenuEventHandler OnOpenConfirmationOnExitToMainMenu;
	public event MenuEventHandler OnCloseConfirmationOnExitToMainMenu;

	public bool IsConfirmationOnExitToMainMenuOpened { get; private set; }
	public bool IsPauseMenuOpened { get; private set; }
	public bool IsJournalMenuOpened { get; private set; }
	public bool IsWeaponWheelMenuOpened { get; private set; }
	public bool IsAnyMenuOpened { get; private set; }
	public bool IsDialogueMenuOpened { get; private set; }

	public bool IsInteractionHUDOpened { get; private set; }

	public bool IsInteractionMenuOpened { get; private set; }

	public bool IsCutsceneMenuOpened {  get; private set; }

	public bool IsMainMenuBeingLoaded { get; private set; }

	private IInputDevice _inputDevice;
	private GameController _gameController;
	private GameScenesManager _gameSceneManager;

	private Stack<int> _pauseMenuLevel = new Stack<int>();
	public Stack<int> PauseMenuLevel => _pauseMenuLevel;

	public void Initialize(
		Bootstrap bootstrap,
		GameController gameController,
		IInputDevice inputDevice,
		GameScenesManager gameSceneManager)
	{
		_bootstrap = bootstrap;	
		_inputDevice = inputDevice;
		_gameController = gameController;
		_gameSceneManager = gameSceneManager;
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;

		IsPauseMenuOpened = false;
		IsWeaponWheelMenuOpened = false;
		IsAnyMenuOpened = false;
		_gameController.OnPlayerLateDeath += OpenPauseMenu;

		_gameSceneManager.OnBeginLoadingGameplayScene += ClosePauseMenu;
		_gameSceneManager.OnBeginLoadingGameplayScene += CloseWeaponWheelMenu;
		_gameSceneManager.OnBeginLoadingGameplayScene += CloseInteractionHUD;
		//_gameSceneManager.OnBeginLoadingGameplayScene += CloseInteractionMenu;
		_gameSceneManager.OnBeginLoadingGameplayScene += CloseDialogueMenu;
		_gameSceneManager.OnBeginLoadingGameplayScene += CloseCutsceneMenu;

		_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += ClosePauseMenu;
		_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += CloseWeaponWheelMenu;
		_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += CloseInteractionHUD;
		//_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += CloseInteractionMenu;
		_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += CloseDialogueMenu;
		_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += CloseCutsceneMenu;

		_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += () => IsMainMenuBeingLoaded = true;
		_gameSceneManager.OnEndLoadingMainMenuOrEndGameTitlesScene += () => IsMainMenuBeingLoaded = false;

		Debug.Log("MenuManager Initialized");
	}

	public void PushPauseMenuLevel()
	{
		_pauseMenuLevel.Push(1);
		Debug.Log($"PauseStack is: {_pauseMenuLevel.Count}");
	}

	public void PopPauseMenuLevel()
	{
		_pauseMenuLevel.Pop();
		Debug.Log($"PauseStack is: {_pauseMenuLevel.Count}");
	}

	void Update()
	{
		if (!_bootstrap.IsBootstrapInitialized)
			return;


		//Debug.Log(Time.deltaTime);

		//Debug.Log(_gameController.IsMainMenuOpen);
		//Debug.Log(_gameController.IsPauseMenuAvailable);
		//Debug.Log(_gameController.IsPlayerAbleToMove);
		//Debug.Log(_gameController.IsGameAbleToSave);

		if (_inputDevice.GetKeyPauseMenu() && !_gameController.IsMainMenuOrEndGameTitlesActive)
		{
			if (IsJournalMenuOpened == false)
			{
				if (_pauseMenuLevel.Count == 0)
				{
					if (!IsInteractionMenuOpened)
					{
						OpenPauseMenu();
					}
					else
					{
						CloseInteractionMenu();
					}
				}
				else if (_pauseMenuLevel.Count == 1)
				{
					if (_gameController.IsPlayerDead || _gameController.IsMainMenuOrEndGameTitlesActive)
					{

					}
					else
					{
						ClosePauseMenu();
					}

					if (IsDialogueMenuOpened)
					{
						OnCloseMenuBackground?.Invoke();
						OnClosePauseMenuDuringOpenedDialogueMenu?.Invoke();
					}
					if (IsCutsceneMenuOpened)
					{
						OnCloseMenuBackground?.Invoke();
						OnClosePauseMenuDuringOpenedCutsceneMenu?.Invoke();
					}
				}
				else if (_pauseMenuLevel.Count == 2 && IsConfirmationOnExitToMainMenuOpened == true)
				{
					CloseConfirmationOnExitToMainMenu();
				}
			}
			else
			{
				CloseJournalMenu();
			}
		}

		if (_inputDevice.GetKeyJournalMenu() && !_gameController.IsMainMenuOrEndGameTitlesActive)
		{
			if (IsPauseMenuOpened || IsInteractionMenuOpened || IsDialogueMenuOpened || IsCutsceneMenuOpened)
			{

			}
			else
			{
				if (_pauseMenuLevel.Count == 0)
				{
					OpenJournalMenu();
				}
				else if (_pauseMenuLevel.Count == 1)
				{
					CloseJournalMenu();
				}
			}
		}

		//Debug.Log(_pauseMenuLevel.Count);
	}

	public void OpenConfirmationOnExitToMainMenu()
	{
		IsConfirmationOnExitToMainMenuOpened = true;
		OnOpenConfirmationOnExitToMainMenu?.Invoke();
	}

	public void CloseConfirmationOnExitToMainMenu()
	{
		IsConfirmationOnExitToMainMenuOpened = false;
		OnCloseConfirmationOnExitToMainMenu?.Invoke();
	}

	public void OpenPauseMenu()
	{
		if (IsWeaponWheelMenuOpened)
		{
			CloseWeaponWheelMenu();
		}
		OnOpenMenuBackground?.Invoke();
		PushPauseMenuLevel();
		OnOpenPauseMenu?.Invoke();
		IsPauseMenuOpened = true;
		OpenAnyMenu();
		_gameController.MakePlayerNonControllable();

		Time.timeScale = 0f;

		Debug.Log("PauseMenu opened");
	}

	public void ClosePauseMenu()
	{
		OnClosePauseMenu?.Invoke();
		
		IsPauseMenuOpened = false;
		if (_pauseMenuLevel.Count > 0)
			PopPauseMenuLevel();

		if (IsInteractionMenuOpened || IsDialogueMenuOpened || IsCutsceneMenuOpened)
		{
			
		}
		else
		{
			OnCloseMenuBackground?.Invoke();
			CloseAnyMenu();
			_gameController.MakePlayerControllable();
			Time.timeScale = 1f;
		}

		if(!IsPauseMenuOpened && IsCutsceneMenuOpened)
		{
			Cursor.lockState = CursorLockMode.Locked;
			Cursor.visible = false;
		}

		Debug.Log("PauseMenu closed");
	}

	public void OpenJournalMenu()
	{
		if (IsWeaponWheelMenuOpened)
		{
			CloseWeaponWheelMenu();
		}
		OnOpenMenuBackground?.Invoke();
		PushPauseMenuLevel();
		OnOpenJournalMenu?.Invoke();
		IsJournalMenuOpened = true;
		OpenAnyMenu();
		_gameController.MakePlayerNonControllable();

		Time.timeScale = 0f;

		Debug.Log("JournalMenu opened");
	}

	public void CloseJournalMenu()
	{
		OnCloseJournalMenu?.Invoke();
		IsJournalMenuOpened = false;

		PopPauseMenuLevel();

		CloseAnyMenu();
		OnCloseMenuBackground?.Invoke();

		Time.timeScale = 1f;
		_gameController.MakePlayerControllable();

		Debug.Log("JournalMenu Closed");
	}

	public void OpenCutsceneMenu()
	{
		IsCutsceneMenuOpened = true;
		OpenAnyMenu();

		OnOpenCutsceneMenu?.Invoke();
		Debug.Log("CutsceneMenu opened");
	}

	public void CloseCutsceneMenu()
	{
		CloseAnyMenu();
		IsCutsceneMenuOpened = false;
		OnCloseCutsceneMenu?.Invoke();
		OnCloseMenuBackground?.Invoke();
		
		Debug.Log("CutsceneMenu closed");
	}
	public void OpenWeaponWheelMenu()
	{
		OpenAnyMenu();
		IsWeaponWheelMenuOpened = true;
		OnOpenWeaponWheelMenu?.Invoke();

		Time.timeScale = 0.2f;

		Debug.Log("WeaponWheelMenu opened");
	}

	public void CloseWeaponWheelMenu()
	{
		CloseAnyMenu();
		IsWeaponWheelMenuOpened = false;
		OnCloseWeaponWheelMenu?.Invoke();

		Time.timeScale = 1;

		Debug.Log("WeaponWheelMenu closed");
	}

	public void OpenAnyMenu()
	{
		IsAnyMenuOpened = true;

		if (IsDialogueMenuOpened || IsCutsceneMenuOpened)
		{

		}
		else
		{
			OnOpenAnyMenu?.Invoke();
		}

		if (!_gameController.IsMainMenuOrEndGameTitlesActive)
		{
			CloseInteractionHUD();

			if (IsCutsceneMenuOpened && IsPauseMenuOpened)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
			if(!IsCutsceneMenuOpened)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
		}
	}

	public void CloseAnyMenu()
	{
		Debug.Log("CloseAnyMenu");
		IsAnyMenuOpened = false;
	
		OnCloseAnyMenu?.Invoke();
		if (!_gameController.IsMainMenuOrEndGameTitlesActive)
		{
			if (!IsMainMenuBeingLoaded)
			{
				OpenInteractionHUD();
			}

			if (IsCutsceneMenuOpened && !IsPauseMenuOpened)
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
			}
			if (!IsCutsceneMenuOpened)
			{
				Cursor.lockState = CursorLockMode.Locked;
				Cursor.visible = false;
			}
			if (IsDialogueMenuOpened)
			{
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
			}
		}
	}

	public void OpenInteractionHUD()
	{
		IsInteractionHUDOpened = true;
		OnOpenInteractionHUD?.Invoke();
		
		Debug.Log("InteractionHUD opened");
	}

	public void CloseInteractionHUD()
	{
		OnCloseInteractionHUD?.Invoke();

		IsInteractionHUDOpened = false;

		Debug.Log("InteractionHUD closed");
	}

	public void OpenInteractionMenu()
	{
		IsInteractionMenuOpened = true;
		Time.timeScale = 0;
		_gameController.MakePlayerNonControllable();
		OnOpenMenuBackground?.Invoke();
		OpenAnyMenu();
		OnOpenInteractionMenu?.Invoke();
		
		Debug.Log("InteractionMenu opened");
	}

	public void CloseInteractionMenu()
	{
		IsInteractionMenuOpened = false;
		Time.timeScale = 1;
		OnCloseInteractionMenu?.Invoke();
		_gameController.MakePlayerControllable();
		OnCloseMenuBackground?.Invoke();
		CloseAnyMenu();
		Debug.Log("InteractionMenu closed");
	}

	public void OpenDialogueMenu()
	{
		IsDialogueMenuOpened = true;
		Time.timeScale = 0;
		_gameController.MakePlayerNonControllable();
		OpenAnyMenu();
		OnOpenDialogueMenu?.Invoke();
		
		Debug.Log("DialogueMenu opened");
	}

	public void CloseDialogueMenu()
	{
		IsDialogueMenuOpened = false;
		Time.timeScale = 1;
		OnCloseDialogueMenu?.Invoke();
		_gameController.MakePlayerControllable();
		CloseAnyMenu();
		Debug.Log("DialogueMenu closed");
	}
}