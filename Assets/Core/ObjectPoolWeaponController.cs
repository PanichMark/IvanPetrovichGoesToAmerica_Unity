using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolWeaponController : MonoBehaviour
{
	private Sprite _decalSpriteDefault;
	private Sprite _decalSpriteBlood;
	private bool _isBloodVisible;
	private int _maxInstances = 50;
	private List<SpriteRenderer> _decalList = new List<SpriteRenderer>();
	private Transform _decalParent;
	private int _currentIndex = 0;
	private MenuPauseSubmenuSettingsSectionGeneralController _pauseSubMenuSettingsSectionGeneralController;
	private GameScenesManager _gameSceneManager;
	private ObjectPoolWeaponList _objectPoolWeaponList;
	private Bootstrap _bootstrap;

	public void Initialize(
		Bootstrap bootstrap,
		GameScenesManager gameSceneManager,
		MenuPauseSubmenuSettingsSectionGeneralController pauseSubMenuSettingsSectionGeneralController)
	{
		_bootstrap = bootstrap;
		_gameSceneManager = gameSceneManager;
		_pauseSubMenuSettingsSectionGeneralController = pauseSubMenuSettingsSectionGeneralController;
		_objectPoolWeaponList = _bootstrap.GameData.GameObjectPoolsList.ObjectPoolWeaponList;

		_decalSpriteDefault = _objectPoolWeaponList.BulletHoldSolid.objectPoolSprite;
		_decalSpriteBlood = _objectPoolWeaponList.BulletHoldBlood.objectPoolSprite;

		_isBloodVisible = true;
		RecreatePool();

		_gameSceneManager.OnBeginLoadingGameplayScene += RecreatePool;
		_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += RecreatePool;

		_pauseSubMenuSettingsSectionGeneralController.OnShowBlood += ShowBloodDecals;
		_pauseSubMenuSettingsSectionGeneralController.OnHideBlood += HideBloodDecals;

		Debug.Log("BulletHoleManager Initialized");
	}

	private void RecreatePool()
	{
		if (_decalParent != null)
		{
			Destroy(_decalParent.gameObject);
		}

		_decalList = new List<SpriteRenderer>();

		_decalParent = new GameObject("Decals").transform;

		for (int i = 0; i < _maxInstances; i++)
		{
			GameObject go = new GameObject($"Pooled_Decal_{i}", typeof(SpriteRenderer));
			go.transform.SetParent(_decalParent);

			SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
			sr.sprite = _decalSpriteDefault;
			sr.sortingOrder = -1;
			go.transform.localScale = Vector3.one * 0.05f;

			go.SetActive(false);

			_decalList.Add(sr);
		}

		_currentIndex = 0;
	}

	public void SpawnDecal(Vector3 position, Quaternion rotation, bool isBloodTarget, Transform parentTransform)
	{
		/*
		if (_currentIndex < _maxInstances && _decalList[_currentIndex] != null)
		{
			SpriteRenderer sr = _decalList[_currentIndex];
			sr.gameObject.SetActive(true);
			sr.transform.position = position;
			sr.transform.rotation = rotation * Quaternion.Euler(-90f, 0, 0);
			sr.transform.Translate(0, 0, 0.01f, Space.Self);

			if (isBloodTarget)
			{
				sr.sprite = _decalSpriteBlood;
				sr.enabled = _isBloodVisible;
			}
			else
			{
				sr.sprite = _decalSpriteDefault;
				sr.enabled = true;
			}

			sr.transform.SetParent(parentTransform);

			_currentIndex++;
			if (_currentIndex >= _maxInstances)
			{
				_currentIndex = 0;
			}
		}
		*/

		// ill work on Bullet Decals later OK
	}

	public void ReturnSpecificDecalsToPool(SpriteRenderer[] decalsToReturn)
	{
		if (decalsToReturn == null) return;

		foreach (var sr in decalsToReturn)
		{
			// Проверяем, что объект принадлежит нашему пулу и сейчас активен
			if (sr != null && _decalList.Contains(sr) && sr.gameObject.activeSelf)
			{
				sr.transform.SetParent(_decalParent, false);
				sr.transform.localPosition = Vector3.zero;
				sr.transform.localRotation = Quaternion.identity;
				sr.transform.localScale = Vector3.one * 0.05f;

				sr.gameObject.SetActive(false);
			}
		}
	}

	public void HideBloodDecals()
	{
		_isBloodVisible = false;
		foreach (var sr in _decalList)
		{
			if (sr.gameObject.activeSelf && sr.sprite == _decalSpriteBlood)
			{
				sr.enabled = false;
			}
		}
	}

	public void ShowBloodDecals()
	{
		_isBloodVisible = true;
		foreach (var sr in _decalList)
		{
			if (sr.gameObject.activeSelf && sr.sprite == _decalSpriteBlood)
			{
				sr.enabled = true;
			}
		}
	}
}