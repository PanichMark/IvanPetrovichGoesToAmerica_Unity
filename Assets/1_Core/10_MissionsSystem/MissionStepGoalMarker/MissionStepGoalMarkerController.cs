using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MissionStepGoalMarkerController : MonoBehaviour
{
	private MissionsManager _missionsManager;
	private GameObject _imageMissionGoalMarker;
	private RectTransform _imageMissionGoalMarkerRectTransform;
	private Camera _playerCameraComponent;
	private GameObject _gameObjectMissionGoal;
	private GameScenesManager _gameSceneManager;
	private float _markerOffset = 20f;
	private float _markerHeight;
	private Bootstrap _bootstrap;
	private MissionStep _currentMissionStepCache;
	private float _markerBorderOffset = 45f;

	public void Initialize(
		Bootstrap bootstrap,
		GameScenesManager gameSceneManager,
		MissionsManager missionsManager,
		GameObject playerCamera,
		GameObject imageMissionGoalMarker)
	{
		_bootstrap = bootstrap;
		_missionsManager = missionsManager;
		_imageMissionGoalMarker = imageMissionGoalMarker;
		_imageMissionGoalMarkerRectTransform = _imageMissionGoalMarker.GetComponent<RectTransform>();
		_playerCameraComponent = playerCamera.GetComponent<Camera>();
		_gameSceneManager = gameSceneManager;
		_missionsManager.OnCurrentStepChanged += HandleStepChanged;
		//HandleStepChanged();
		_gameSceneManager.OnEndLoadingGameplayScene += HandleStepChanged;
		//Invoke(nameof(RequestRecheck), 0.1f);

		_markerHeight = _imageMissionGoalMarkerRectTransform.rect.height;

		Debug.Log("MissionGoalMarkerController Initialized");
	}

	private void HandleStepChanged()
	{
		//Debug.Log("STEP CHANGED");
		UpdateCurrentStepCache();

		StartCoroutine(FindActiveTargetObject());

		//bool shouldBeVisible = targetObject != null;
	}


	private IEnumerator FindActiveTargetObject()
	{
		yield return null; // wait for 1 frame to RunTIme instantiated MissionStep Goals GotSet as MarkerGoals!!!

		//Debug.Log("FIND 1111");
		if (_currentMissionStepCache == null)
		{
			//Debug.Log("NULL EMPTY");
			_imageMissionGoalMarker.SetActive(false);
			_gameObjectMissionGoal = null;
			yield return null;
		}
		//Debug.Log("FIND 222222");
		if (_currentMissionStepCache.ShowMissionMarker == false)
		{
			//Debug.Log("DONT SHOW NULL!");
			//Debug.Log(_currentMissionStepCache.ShowMissionMarker);
			_imageMissionGoalMarker.SetActive(false);
			_gameObjectMissionGoal = null;
			yield return null;
		}
		//Debug.Log("FIND 3333333");
		_imageMissionGoalMarker.SetActive(true);

		if (SceneManager.sceneCount > 1)
		{
			if (SceneManager.GetSceneAt(1).name == GameScenesSystemEnum.Scene_System_Test.ToString())
			{
				_imageMissionGoalMarker.SetActive(false);
			}
		}
		//Debug.Log("FIND 444444");
		if (_currentMissionStepCache.MissionStepGoalMarkerObject != null)
		{
			_gameObjectMissionGoal = _currentMissionStepCache.MissionStepGoalMarkerObject;
			yield return null;
		}
		else
		{
			Debug.Log($"!!!NO MARKER GAMEOBJECT!!! IN {_currentMissionStepCache}");
		}

		//Debug.Log("[MissionMarker] Активных целей для отслеживания не найдено.");
		yield return null;
	}

	private void Update()
	{
		if (!_bootstrap.IsBootstrapInitialized || _gameObjectMissionGoal == null)
		{
			return; 
		}

		Vector3 screenPoint = _playerCameraComponent.WorldToViewportPoint(_gameObjectMissionGoal.transform.position);

		if (screenPoint.z <= 0)
		{
			return;
		}

		bool isOnScreenX = screenPoint.x >= 0 && screenPoint.x <= 1;
		bool isOnScreenY = screenPoint.y >= 0 && screenPoint.y <= 1;

		float xPos;
		if (!isOnScreenX)
		{
			if (screenPoint.x < 0)
			{
				xPos = Mathf.Clamp01(screenPoint.x) * Screen.width + _markerBorderOffset;
			}
			else
			{
				xPos = Mathf.Clamp01(screenPoint.x) * Screen.width - _markerBorderOffset;
			}
		}
		else
		{
			xPos = screenPoint.x * Screen.width;
		}

		float yPos;
		if (!isOnScreenY)
		{
			if (screenPoint.y < 0)
			{
				yPos = Mathf.Clamp01(screenPoint.y) * Screen.height + _markerBorderOffset;
			}
			else
			{
				yPos = Mathf.Clamp01(screenPoint.y) * Screen.height - _markerBorderOffset;
			}
		}
		else
		{
			yPos = screenPoint.y * Screen.height;
		}

		if (isOnScreenX)
		{
			if (screenPoint.x < 0)
			{
				xPos -= _markerOffset;
			}
			else if (screenPoint.x > 1)
			{
				xPos += _markerOffset;
			}
		}

		if (isOnScreenY)
		{
			if (screenPoint.y < 0)
			{
				yPos -= _markerOffset;
			}
			else if (screenPoint.y > 1)
			{
				yPos += _markerHeight + _markerOffset;
			}
		}

		_imageMissionGoalMarkerRectTransform.anchoredPosition = new Vector2(xPos, yPos);
	}

	private void UpdateCurrentStepCache()
	{
		if (_missionsManager.ActiveMission == null || _missionsManager.CurrentStepIndex < 0)
		{
			_currentMissionStepCache = null;
			return;
		}

		try
		{
			_currentMissionStepCache = _missionsManager.ActiveMission.MissionSteps[_missionsManager.CurrentStepIndex];
			//Debug.Log(_currentMissionStepCache);
		}
		catch (System.IndexOutOfRangeException)
		{
			_currentMissionStepCache = null;
		}
	}
}