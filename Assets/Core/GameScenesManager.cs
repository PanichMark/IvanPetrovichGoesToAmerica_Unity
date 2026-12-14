using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameScenesManager : MonoBehaviour, IJsonSaveLoad
{
	public bool IsWaitingForNewGameplayDataToLoad { get; private set; }
	public bool IsWaitingForOldGameplayDataToSave { get; private set; }
	public bool HasLoadedGameplayScene { get; private set; }
	private GameController _gameController;
	private LocalizationManager _localizationManager;
	private GameObject _canvasLoadingScreen;
	private TMP_Text _textComponentLoadingReady;
	private GameObject _textLoadingReady;
	private GameObject _textMissionName;
	private GameObject _backgroundLoadingIsReady;
	private TMP_Text _textComponentMissionName;
	private GameObject _textSceneName;
	private TMP_Text _textComponentSceneName;
	private GameObject _textSceneDescription;
	private TMP_Text _textComponentSceneDescription;
	private GameObject _sliderLoadingStatus;
	private Slider _sliderComponentLoadingStatus;
	private GameObject _imageLoadingScreen;
	private Image _imageComponentLoadingScreen;
	private GameScenesList _gameScenesList;
	public delegate void LoadSceneHandler();
	public event LoadSceneHandler OnBeginLoadingMainMenuScene;
	private GameObject _loadingScreenInfo;
	public event LoadSceneHandler OnBeginLoadingMainMenuOrEndGameTitlesScene;
	public event LoadSceneHandler OnEndLoadingMainMenuOrEndGameTitlesScene;
	public event LoadSceneHandler OnEndLoadingMainMenuScene;
	public event LoadSceneHandler OnBeginLoadingGameplayScene;

	public event LoadSceneHandler OnEndLoadingGameplayScene;
	public bool IsLoadingAnyScene { get; private set; }

	public event LoadSceneHandler OnGameplaySceneReady;
	
	public GameScenesSystemEnum PreviousScene { get; private set; }

	private bool _wasPreviouslyCopiedToTEMP;

	public bool WasInitialSceneLoaded { get; private set; }

	public void Initialize(
		GameController gameController,
		LocalizationManager localizationManager,
		GameScenesList gameScenesList,
		GameObject canvasLoadingScreen,
		ViewModelLoadingScreen viewModelSceneLoadingScreen)
	{
		_gameController = gameController;
		_localizationManager = localizationManager;
		_textLoadingReady = viewModelSceneLoadingScreen.TextLoadingIsReady;
		_gameScenesList = gameScenesList;
		_textComponentLoadingReady = _textLoadingReady.GetComponent<TMP_Text>();
		_canvasLoadingScreen = canvasLoadingScreen;
		_textSceneName = viewModelSceneLoadingScreen.TextSceneName;
		_textComponentSceneName = _textSceneName.GetComponent<TMP_Text>();
		_textSceneDescription = viewModelSceneLoadingScreen.TextSceneDescription;
		_textComponentSceneDescription = _textSceneDescription.GetComponent<TMP_Text>();
		_sliderLoadingStatus = viewModelSceneLoadingScreen.SliderSceneLoadingStatus;
		_sliderComponentLoadingStatus = _sliderLoadingStatus.GetComponent<Slider>();
		_imageLoadingScreen = viewModelSceneLoadingScreen.ImageScene;
		_imageComponentLoadingScreen = viewModelSceneLoadingScreen.ImageScene.GetComponent<Image>();
		_loadingScreenInfo = viewModelSceneLoadingScreen.LoadingScreenInfo;
		_textMissionName = viewModelSceneLoadingScreen.TextMissionName;
		_textComponentMissionName = viewModelSceneLoadingScreen.TextMissionName.GetComponent<TMP_Text>();
		_backgroundLoadingIsReady = viewModelSceneLoadingScreen.BackgroundLoadingIsReady;
		_localizationManager.OnLanguageChanged += ChangeLanguage;

		//_isInitialSceneLoad = true;
		Debug.Log("GameSceneManager Initialized");
	}

	private void ChangeLanguage(LocalizationManager localizationManager)
	{
		_localizationManager = localizationManager;
	}

	public IEnumerator LoadGameplayScene(GameScenesGameplayEnum scene)
	{
		IsLoadingAnyScene = true;
		_imageComponentLoadingScreen.color = Color.white;
		_loadingScreenInfo.SetActive(true);
		Debug.Log($"Loading scene {scene} Started Initial");

		HasLoadedGameplayScene = false;
		_gameController.GameplaySceneLoadBegan();

		OnBeginLoadingGameplayScene?.Invoke();
		_canvasLoadingScreen.SetActive(true);
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		Time.timeScale = 0f;

		string sceneName = scene.ToString();
		string missionName = null;

		Sprite spriteToUse = null;

		int currentSceneData = 0;

		for (currentSceneData = 0; currentSceneData < _gameScenesList.GameScenes.Count; currentSceneData++)
		{
			if (_gameScenesList.GameScenes[currentSceneData].GameScene.ToString() == sceneName)
			{
				spriteToUse = _gameScenesList.GameScenes[currentSceneData].SceneLoadingScreenImage;

				if (_gameScenesList.GameScenes[currentSceneData].GameScene != GameScenesSystemEnum.Scene_System_Test)
				{
					missionName = _gameScenesList.GameScenes[currentSceneData].SceneGameMission.MissionName.ToString();
				}
				else
				{
					missionName = GameMissionsNamesEnum.Mission_Test.ToString();
				}
				break;
			}
		}

		_imageComponentLoadingScreen.sprite = spriteToUse;

		_textComponentMissionName.text = _localizationManager.GetLocalizedString(missionName);
		_textComponentSceneName.text = _localizationManager.GetLocalizedString(sceneName);

		_sliderLoadingStatus.SetActive(true);
		_sliderComponentLoadingStatus.value = 0f;
		_textLoadingReady.SetActive(false);
		_textSceneName.SetActive(true);
		_backgroundLoadingIsReady.SetActive(false);
		_textSceneDescription.SetActive(true);

		TextAsset descriptionTextAsset = null;

		if (_localizationManager.CurrentLanguage == Languages.Russian)
		{
			descriptionTextAsset = _gameScenesList.GameScenes[currentSceneData].SceneDescription_RU;
		}
		if (_localizationManager.CurrentLanguage == Languages.English)
		{
			descriptionTextAsset = _gameScenesList.GameScenes[currentSceneData].SceneDescription_EN;
		}

		if (descriptionTextAsset != null)
		{
			_textComponentSceneDescription.text = descriptionTextAsset.text;
		}
		else
		{
			_textComponentSceneDescription.text = ($"SCENE DESCRIPTION FOR \"{_localizationManager.CurrentLanguage}\" NOT FOUND");
			Debug.LogWarning($"SCENE DESCRIPTION FOR \"{_localizationManager.CurrentLanguage}\" NOT FOUND");
		}

		if (SceneManager.sceneCount > 1)
		{
			Scene loadedScene = SceneManager.GetSceneAt(1);

			PreviousScene = (GameScenesSystemEnum)Enum.Parse(typeof(GameScenesSystemEnum), loadedScene.name);

			if (loadedScene.isLoaded && loadedScene.buildIndex != SceneManager.GetActiveScene().buildIndex)
			{
				float unloadProgress = 0f;
				float unloadTarget = 0.25f;

				if (WasInitialSceneLoaded)
				{
					if (!_wasPreviouslyCopiedToTEMP)
					{
						IsWaitingForOldGameplayDataToSave = true;
						yield return new WaitUntil(() => IsWaitingForOldGameplayDataToSave == false);
					}
					_wasPreviouslyCopiedToTEMP = false;
				}

				Debug.Log($"Unloading scene {loadedScene.name} Started");

				AsyncOperation unloadOperation = SceneManager.UnloadSceneAsync(loadedScene);
				var unloadingSceneName = loadedScene.name;
				while (!unloadOperation.isDone)
				{
					unloadProgress = Mathf.Lerp(0, unloadTarget, unloadOperation.progress);
					_sliderComponentLoadingStatus.value = unloadProgress;
					yield return null;
				}
				_sliderComponentLoadingStatus.value = unloadTarget;

				Debug.Log($"Unloading scene {unloadingSceneName} Ended");
			}
		}

		Debug.Log($"Loading scene {sceneName} Started");

		AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);

		float loadProgress = 0.25f;
		float loadTarget = 0.5f;

		while (!operation.isDone)
		{
			float loadProgressForSlider = Mathf.Lerp(loadProgress, loadTarget, operation.progress / 0.9f);

			_sliderComponentLoadingStatus.value = loadProgressForSlider;

			yield return null;
		}
		Time.timeScale = 0f;
		HasLoadedGameplayScene = true;
		IsWaitingForNewGameplayDataToLoad = true;


		Debug.Log($"Loading scene {sceneName} Ended");

		OnEndLoadingGameplayScene?.Invoke();

		_gameController.BlockInput();

		yield return new WaitUntil(() => IsWaitingForNewGameplayDataToLoad == false);

		_sliderComponentLoadingStatus.value = 1f;
		_sliderLoadingStatus.SetActive(false);
		_textLoadingReady.SetActive(true);
		_backgroundLoadingIsReady.SetActive(true);
		_textComponentLoadingReady.text = _localizationManager.GetLocalizedString("UI_LoadingScreen_LoadingIsReady");

		yield return new WaitUntil(() => Input.anyKeyDown);
		_gameController.GameplaySceneLoadEnded();
		_canvasLoadingScreen.SetActive(false);

		_gameController.UnblockInput();

		Time.timeScale = 1f;

		WasInitialSceneLoaded = true;
		Debug.Log($"Loading scene {sceneName} Ended Initial");
		OnGameplaySceneReady?.Invoke();
		IsLoadingAnyScene = false;
		yield return null;
	}

	public IEnumerator LoadMainMenuScene()
	{
		IsLoadingAnyScene = true;
		_imageComponentLoadingScreen.color = Color.black;
		_loadingScreenInfo.SetActive(false);
		_gameController.MainMenuOrEndGameTitlesSceneLoadBegan();
		OnBeginLoadingMainMenuScene?.Invoke();
		OnBeginLoadingMainMenuOrEndGameTitlesScene?.Invoke();
		_canvasLoadingScreen.SetActive(true);

		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		Time.timeScale = 0f;

		_sliderLoadingStatus.SetActive(false);
		_backgroundLoadingIsReady.SetActive(false);
		_textSceneName.SetActive(false);
		_textSceneDescription.SetActive(false);
		_textLoadingReady.SetActive(false);

		Sprite spriteToUse = _gameScenesList.GameScenes[0].SceneLoadingScreenImage;
		// Main Menu scene is the first one in the list!

		_imageComponentLoadingScreen.sprite = spriteToUse;

		if (SceneManager.sceneCount > 1)
		{
			Scene loadedScene = SceneManager.GetSceneAt(1);

			PreviousScene = (GameScenesSystemEnum)Enum.Parse(typeof(GameScenesSystemEnum), loadedScene.name);

			if (loadedScene.isLoaded && loadedScene.buildIndex != SceneManager.GetActiveScene().buildIndex)
			{
				Debug.Log("Начало выгрузки сцены: " + loadedScene.name);

				SceneManager.UnloadSceneAsync(loadedScene);
				yield return new WaitUntil(() => !loadedScene.isLoaded);

				Debug.Log("Завершение выгрузки сцены: " + loadedScene.name);
			}
		}
		Debug.Log("Scene_MainMenu loading started");
		AsyncOperation operation = SceneManager.LoadSceneAsync(GameScenesSystemEnum.Scene_System_MainMenu.ToString(), LoadSceneMode.Additive);

		while (!operation.isDone)
		{
			yield return null;
		}

		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;

		Time.timeScale = 1f;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		OnEndLoadingMainMenuOrEndGameTitlesScene?.Invoke();
		OnEndLoadingMainMenuScene?.Invoke();
		_gameController.MainMenuOrEndGameTitlesSceneLoadEnded();
		Debug.Log("Scene_MainMenu loading ended");

		_canvasLoadingScreen.SetActive(false);

		WasInitialSceneLoaded = true;
		IsLoadingAnyScene = false;
		yield return null;
	}

	public IEnumerator LoadEndGameTitlesScene()
	{
		IsLoadingAnyScene = true;
		_imageComponentLoadingScreen.color = Color.black;
		_loadingScreenInfo.SetActive(false);
		_gameController.MainMenuOrEndGameTitlesSceneLoadBegan();
		OnBeginLoadingMainMenuOrEndGameTitlesScene?.Invoke();
		_canvasLoadingScreen.SetActive(true);
		_backgroundLoadingIsReady.SetActive(false);

		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		Time.timeScale = 0f;

		_sliderLoadingStatus.SetActive(false);
		_textSceneName.SetActive(false);
		_textSceneDescription.SetActive(false);
		_textLoadingReady.SetActive(false);

		Sprite spriteToUse = _gameScenesList.GameScenes[1].SceneLoadingScreenImage;
		// End Game Titles scene is the Second one in the list!

		_imageComponentLoadingScreen.sprite = spriteToUse;

		if (SceneManager.sceneCount > 1)
		{
			Scene loadedScene = SceneManager.GetSceneAt(1);

			PreviousScene = (GameScenesSystemEnum)Enum.Parse(typeof(GameScenesSystemEnum), loadedScene.name);

			if (loadedScene.isLoaded && loadedScene.buildIndex != SceneManager.GetActiveScene().buildIndex)
			{
				Debug.Log("Начало выгрузки сцены: " + loadedScene.name);

				SceneManager.UnloadSceneAsync(loadedScene);
				yield return new WaitUntil(() => !loadedScene.isLoaded);

				Debug.Log("Завершение выгрузки сцены: " + loadedScene.name);
			}
		}
		Debug.Log("Scene_MainMenu loading started");
		AsyncOperation operation = SceneManager.LoadSceneAsync(GameScenesSystemEnum.Scene_System_EndGameTitles.ToString(), LoadSceneMode.Additive);

		while (!operation.isDone)
		{
			yield return null;
		}

		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;

		Time.timeScale = 1f;

		OnEndLoadingMainMenuOrEndGameTitlesScene?.Invoke();
		_gameController.MainMenuOrEndGameTitlesSceneLoadEnded();

		_canvasLoadingScreen.SetActive(false);

		WasInitialSceneLoaded = true;
		IsLoadingAnyScene = false;
		yield return null;
	}

	public IEnumerator SaveJsonData(JsonSavefile data)
	{
		data.Scene = (GameScenesGameplayEnum)System.Enum.Parse(typeof(GameScenesGameplayEnum), SceneManager.GetSceneAt(1).name);
		yield return null;
	}

	public IEnumerator LoadJsonData(JsonSavefile data)
	{
		yield return null;
	}

	public void ApplyGameplayDataLoadingFinished()
	{
		IsWaitingForNewGameplayDataToLoad = false;
	}

	public void SavedOldGameplayData()
	{
		IsWaitingForOldGameplayDataToSave = false;
	}

	public void SkipWaitingDueToTEMPcopied()
	{
		_wasPreviouslyCopiedToTEMP = true;
	}

	public void SetLoadingSliderValue(float value)
	{
		_sliderComponentLoadingStatus.value = value;
	}
}