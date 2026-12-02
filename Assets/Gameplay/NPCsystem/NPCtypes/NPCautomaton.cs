using UnityEngine;

public class NPCautomaton : NPCabstract
{
	[SerializeField] private NPCphrasesDataAutomaton _NPCPhrasesDataAutomaton;

	protected override void InitializeNPCabstract()
	{
		_interactionHintMessageAction = _localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Action_TalkTo");
		_interactionHintMessageFail = _localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Fail_CantTalkToPlayerRightNow");

		_NPCphrasesController.InitializeAutomaton(
			this,
			_NPCPhrasesDataAutomaton);
	}

	public override void Interact()
	{
		CallOnInteract();
		StopAllCoroutines();
		_NPCphrasesController.TemporaryShowPhrases();
	}

	protected override void ChangeLangauge(LocalizationManager localizationManager)
	{
		_localizationManager = localizationManager;

		_interactionHintMessageAction = _localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Action_TalkTo");

		_interactionHintMessageFail = _localizationManager.GetLocalizedString("UI_HUD_Interaction_HintMessage_Fail_CantTalkToPlayerRightNow");
	}
}