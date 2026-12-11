using UnityEngine;

public class PlayerWeaponFirstPersonRenderer : MonoBehaviour
{
	private WeaponAbstract _leftHandWeaponComponent;
	private WeaponAbstract _rightHandWeaponComponent;
	private PlayerCameraStateMachineController _playerCameraStateMachine;
	private PlayerWeaponController _weaponController;
	private PlayerWeaponAnimationController _weaponAnimationController;
	private GameScenesManager _gameSceneManager;

	private PlayerInteractionController _interactionController;
	private GameObject _playerFirstPersonHandRight;
	private GameObject _playerFirstPersonHandLeft;
	private GameObject _playerThirdPersonHandRight;
	private GameObject _playerThirdPersonHandLeft;

	public void Initialize(
		GameScenesManager gameSceneManager,
		PlayerCameraStateMachineController playerCameraStateMachineController,
		PlayerInteractionController interactionController,
		PlayerWeaponController weaponController,
		PlayerWeaponAnimationController weaponAnimationController,
		GameObject playerFirstPersonHandRight,
		GameObject playerFirstPersonHandLeft,
		GameObject playerThirdPersonHandRight,
		GameObject playerThirdPersonHandLeft)
	{
		_gameSceneManager = gameSceneManager;
		_playerCameraStateMachine = playerCameraStateMachineController;
		_interactionController = interactionController;
		_weaponController = weaponController;
		_weaponAnimationController = weaponAnimationController;

		_playerFirstPersonHandRight = playerFirstPersonHandRight;
		_playerFirstPersonHandLeft = playerFirstPersonHandLeft;
		
		_playerThirdPersonHandRight = playerThirdPersonHandRight;
		_playerThirdPersonHandLeft = playerThirdPersonHandLeft;

		_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += () => HideFirstPersonHand(_playerFirstPersonHandRight);
		_gameSceneManager.OnBeginLoadingMainMenuOrEndGameTitlesScene += () => HideFirstPersonHand(_playerFirstPersonHandLeft);
		_weaponController.OnWeaponChanged += RegisterWeapons;

		_weaponController.OnShowWeapon += UpdateWeaponVisibility;
		_weaponController.OnHideWeapon += UpdateWeaponVisibility;

		_playerCameraStateMachine.OnFirstPersonCameraState += UpdateWeaponRightVisibility;
		_playerCameraStateMachine.OnThirdPersonCameraState += UpdateWeaponRightVisibility;
		_playerCameraStateMachine.OnFirstPersonCameraState += UpdateWeaponLeftVisibility;
		_playerCameraStateMachine.OnThirdPersonCameraState += UpdateWeaponLeftVisibility;

		_playerCameraStateMachine.OnFirstPersonCameraState += UpdateWeaponRightVisibility;
		_playerCameraStateMachine.OnThirdPersonCameraState += UpdateWeaponRightVisibility;

		_playerCameraStateMachine.OnFirstPersonCameraState += ShowReloadingHelpingHand;
		_playerCameraStateMachine.OnThirdPersonCameraState += ShowReloadingHelpingHand;

		_weaponAnimationController.OnPlayerStartedReloading += ShowReloadingHelpingHand;
		_weaponAnimationController.OnPlayerEndedReloading += HideReloadingHelpingHand;
		_weaponAnimationController.OnShowWeapon += ShowPlayerWeapon;
		_weaponAnimationController.OnHideWeapon += HidePlayerWeapon;

		_weaponAnimationController.OnShowThirdPersonHand += ShowThirdPersonHand;

		Debug.Log("WeaponFirstPersonRender Initialized!");
	}

	private void ShowThirdPersonHand(WeaponHandType handType)
	{
		if (handType == WeaponHandType.Right)
		{
			if (_interactionController.CurrentIThrowable == null)
			{
				ShowBodyPart(_playerThirdPersonHandRight);
			}
		}
		else
		{
			ShowBodyPart(_playerThirdPersonHandLeft);
		}
	}

	public void UpdateWeaponVisibility(WeaponAbstract weapon)
	{
		if (weapon.WeaponHandType == WeaponHandType.Right)
		{
			if (_interactionController.CurrentIThrowable == null)
			{
				UpdateWeaponRightVisibility();
			}
		}
		else
		{
			UpdateWeaponLeftVisibility();
		}
	}

	private void UpdateWeaponRightVisibility()
	{
		if (_weaponController.RightHandWeapon != null)
		{
			if (_playerCameraStateMachine.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
			{
				if (_weaponController.RightHandWeapon.activeInHierarchy)
				{
					ShowPlayerWeapon(_rightHandWeaponComponent.FirstPersonWeaponModelInstance, true);
					HidePlayerWeapon(_rightHandWeaponComponent.ThirdPersonWeaponModelInstance, true);

					HideBodyPart(_playerThirdPersonHandRight);
					ShowFirstPersonHand(_playerFirstPersonHandRight);
				}
			}
			else
			{
				if (_weaponController.RightHandWeapon.activeInHierarchy)
				{
					ShowPlayerWeapon(_rightHandWeaponComponent.ThirdPersonWeaponModelInstance, true);
					HidePlayerWeapon(_rightHandWeaponComponent.FirstPersonWeaponModelInstance, true);

					ShowBodyPart(_playerThirdPersonHandRight);
					HideFirstPersonHand(_playerFirstPersonHandRight);
				}
				else
				{
					ShowBodyPart(_playerThirdPersonHandRight);
					HideFirstPersonHand(_playerFirstPersonHandRight);
				}
			}
		}
		else
		{
			if (_interactionController.CurrentIThrowable == null)
			{
				ShowBodyPart(_playerThirdPersonHandRight);
				HideFirstPersonHand(_playerFirstPersonHandRight);
			}
		}
	}

	private void UpdateWeaponLeftVisibility()
	{
		if (_weaponController.LeftHandWeapon != null)
		{
			if (_playerCameraStateMachine.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
			{
				if (_weaponController.LeftHandWeapon.activeInHierarchy)
				{
					ShowPlayerWeapon(_leftHandWeaponComponent.FirstPersonWeaponModelInstance, true);
					HidePlayerWeapon(_leftHandWeaponComponent.ThirdPersonWeaponModelInstance, true);

					HideBodyPart(_playerThirdPersonHandLeft);
					ShowFirstPersonHand(_playerFirstPersonHandLeft);
				}
			}
			else
			{
				if (_weaponController.LeftHandWeapon.activeInHierarchy)
				{
					ShowPlayerWeapon(_leftHandWeaponComponent.ThirdPersonWeaponModelInstance, true);
					HidePlayerWeapon(_leftHandWeaponComponent.FirstPersonWeaponModelInstance, true);

					ShowBodyPart(_playerThirdPersonHandLeft);
					HideFirstPersonHand(_playerFirstPersonHandLeft);
				}
				else
				{
					ShowBodyPart(_playerThirdPersonHandLeft);
					HideFirstPersonHand(_playerFirstPersonHandLeft);
				}
			}
		}
		else
		{
			ShowBodyPart(_playerThirdPersonHandLeft);
			HideFirstPersonHand(_playerFirstPersonHandLeft);
		}
	}

	public void ShowReloadingHelpingHand()
	{
		if (_weaponAnimationController.IsReloading)
		{
			if (_playerCameraStateMachine.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
			{
				if (_weaponAnimationController.CurrentPlayerReloadingHelpingHand == WeaponHandType.Right)
				{
					HideBodyPart(_playerThirdPersonHandRight);
					ShowFirstPersonHand(_playerFirstPersonHandRight);
				}
				else
				{
					HideBodyPart(_playerThirdPersonHandLeft);
					ShowFirstPersonHand(_playerFirstPersonHandLeft);
				}
			}
			else
			{
				if (_weaponAnimationController.CurrentPlayerReloadingHelpingHand == WeaponHandType.Right)
				{
					ShowBodyPart(_playerThirdPersonHandRight);
					HideFirstPersonHand(_playerFirstPersonHandRight);
				}
				else
				{
					ShowBodyPart(_playerThirdPersonHandLeft);
					HideFirstPersonHand(_playerFirstPersonHandLeft);
				}
			}
		}
	}

	public void HideReloadingHelpingHand()
	{
		//Debug.Log(_weaponAnimationController.CurrentPlayerReloadingHelpingHand);

		if (_playerCameraStateMachine.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
		{
			if (_weaponAnimationController.CurrentPlayerReloadingHelpingHand == WeaponHandType.Right && _weaponController.RightHandWeapon == null)
			{
				ShowBodyPart(_playerThirdPersonHandRight);
				HideFirstPersonHand(_playerFirstPersonHandRight);
			}
			if (_weaponAnimationController.CurrentPlayerReloadingHelpingHand == WeaponHandType.Left && _weaponController.LeftHandWeapon == null)
			{
				ShowBodyPart(_playerThirdPersonHandLeft);
				HideFirstPersonHand(_playerFirstPersonHandLeft);
			}
		}
		/*
		else
		{
			if (_weaponAnimationController.CurrentPlayerReloadingHelpingHand == WeaponHandType.Right)
			{
				HideBodyPart(_playerThirdPersonHandRight);
				ShowFirstPersonHand(_playerFirstPersonHandRight);
			}
			else
			{
				HideBodyPart(_playerThirdPersonHandLeft);
				ShowFirstPersonHand(_playerFirstPersonHandLeft);
			}
		}
		*/
	}

	private void RegisterWeapons(WeaponHandType handType)
	{
		if (handType == WeaponHandType.Left)
		{
			if (_weaponController.LeftHandWeapon != null)
			{
				_leftHandWeaponComponent = _weaponController.LeftHandWeapon.GetComponent<WeaponAbstract>();
			}
			else _leftHandWeaponComponent = null;
		}
		else
		{
			if (_weaponController.RightHandWeapon != null)
			{
				_rightHandWeaponComponent = _weaponController.RightHandWeapon.GetComponent<WeaponAbstract>();
			}
			else _rightHandWeaponComponent = null;
		}
	}

	public void ShowBodyPart(GameObject rootObj)
	{
		Renderer[] renderers = rootObj.GetComponentsInChildren<Renderer>(true);

		foreach (Renderer renderer in renderers)
		{
			if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
			{
				renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
			}
		}
	}

	public void HideBodyPart(GameObject rootObj)
	{
		Renderer[] renderers = rootObj.GetComponentsInChildren<Renderer>(true);

		foreach (Renderer renderer in renderers)
		{
			if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
			{
				renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
			}
		}
	}

	public void ShowFirstPersonHand(GameObject rootObj)
	{
		Renderer[] renderers = rootObj.GetComponentsInChildren<Renderer>(true);

		foreach (Renderer renderer in renderers)
		{
			if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
			{
				renderer.enabled = true;
			}
		}
	}

	public void HideFirstPersonHand(GameObject rootObj)
	{
		Renderer[] renderers = rootObj.GetComponentsInChildren<Renderer>(true);

		foreach (Renderer renderer in renderers)
		{
			if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
			{
				renderer.enabled = false;
			}
		}
	}

	public void ShowPlayerWeapon(GameObject weaponRoot, bool castShadows)
	{
		Renderer[] renderers = weaponRoot.GetComponentsInChildren<Renderer>(true);

		foreach (Renderer renderer in renderers)
		{
			if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
			{
				renderer.enabled = true;                                

				if (castShadows)
				{
					renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;  
				}
				else
				{
					renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
				}
			}
		}
	}

	public void HidePlayerWeapon(GameObject weaponRoot, bool allowShadows)
	{
		Renderer[] renderers = weaponRoot.GetComponentsInChildren<Renderer>(true);

		foreach (Renderer renderer in renderers)
		{
			if (renderer is MeshRenderer || renderer is SkinnedMeshRenderer)
			{
				if (_playerCameraStateMachine.CurrentPlayerCameraStateType == PlayerCameraStateTypes.FirstPerson)
				{
					renderer.enabled = true;
				}
				else
				{
					renderer.enabled = false;
				}

				if (!allowShadows)
				{
					renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; 
				}
				else
				{
					renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; 
				}
			}
		}
	}

	public void ShowBothHandsForWeaponInspectionCutscene()
	{
		//Debug.Log(111);

		HideBodyPart(_playerThirdPersonHandRight);
		ShowFirstPersonHand(_playerFirstPersonHandRight);

		HideBodyPart(_playerThirdPersonHandLeft);
		ShowFirstPersonHand(_playerFirstPersonHandLeft);
	}

	public void Set1stPersonStranglingObjectsToLayer(string layer, WeaponHandType weaponHand)
	{
		_playerFirstPersonHandRight.layer = LayerMask.NameToLayer(layer);
		foreach (Transform child in _playerFirstPersonHandRight.GetComponentsInChildren<Transform>(true))
		{
			child.gameObject.layer = LayerMask.NameToLayer(layer);
		}

		_playerFirstPersonHandLeft.layer = LayerMask.NameToLayer(layer);
		foreach (Transform child in _playerFirstPersonHandLeft.GetComponentsInChildren<Transform>(true))
		{
			child.gameObject.layer = LayerMask.NameToLayer(layer);
		}

		if (weaponHand == WeaponHandType.Right)
		{
			_weaponController.RightHandWeaponComponent.FirstPersonWeaponModelInstance.layer = LayerMask.NameToLayer(layer);
			foreach (Transform child in _weaponController.RightHandWeaponComponent.FirstPersonWeaponModelInstance.GetComponentsInChildren<Transform>(true))
			{
				child.gameObject.layer = LayerMask.NameToLayer(layer);
			}
		}
		else
		{
			_weaponController.LeftHandWeaponComponent.FirstPersonWeaponModelInstance.layer = LayerMask.NameToLayer(layer);
			foreach (Transform child in _weaponController.LeftHandWeaponComponent.FirstPersonWeaponModelInstance.GetComponentsInChildren<Transform>(true))
			{
				child.gameObject.layer = LayerMask.NameToLayer(layer);
			}
		}
	}
}