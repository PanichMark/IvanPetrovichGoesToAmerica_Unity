using System.Collections.Generic;
using UnityEngine;

public interface IInputDevice
{
	float TimeToHoldKeySkipCutscene {  get; }
	float CameraAxisX();
	float CameraAxisY();
	float CameraScroll();
	bool GetKeyPauseMenu();
	bool GetKeyJournalMenu();
	bool GetKeyUp();
	bool GetKeyDown();
	bool GetKeyRight();
	bool GetKeyLeft();
	bool GetKeyChangeCameraView();
	bool GetKeyChangeCameraShoulder();
	bool GetKeyHideWeapons();
	bool GetKeyReload();
	bool GetKeyRun();
	bool GetKeyJump();
	bool GetKeyJumpBeingHeld();
	bool GetKeyCrouch();
	bool GetKeyLegKick();
	bool GetKeyInteract();
	bool GetKeySkipCutscene();
	float GetCurrentSkipCutsceneHoldDuration();
	bool GetKeyRightHandWeaponWheel();
	bool GetKeyLeftHandWeaponWheel();
	bool GetKeyRightHandWeaponAttack();
	bool GetKeyLeftHandWeaponAttack();
	bool GetKeyRightHandWeaponAttackReleased();
	bool GetKeyLeftHandWeaponAttackReleased();
	string GetNameOfKey(InputControls actionName);

	IEnumerable<(InputControls action, KeyCode key)> GetCurrentKeyBindings();
	IReadOnlyDictionary<InputControls, KeyCode> CurrentKeyboardKeyBindings { get; }
	IReadOnlyDictionary<InputControls, KeyCode> GetDefaultKeyBindings();
	void RebindKey(InputControls actionName, KeyCode newKey);
}