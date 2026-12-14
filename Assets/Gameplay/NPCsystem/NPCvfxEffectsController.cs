using UnityEngine;
using System.Collections;

public class NPCvfxEffectsController : MonoBehaviour
{
	private MeshRenderer[] _NPCvfxEffectMeshRenderers;
	private NPCstateMachineController _NPCstateMachineController;
	private Coroutine _currentVFXeffectCoroutine;

	private NPClivingBeing _NPClivingBeing;

	public void Initialize(
		NPClivingBeing NPClivingBeing,
		NPCstateMachineController npcstateMachineController,
		MeshRenderer[] NPCvfxEffectMeshRenderers)
	{
		_NPClivingBeing = NPClivingBeing;
		_NPCstateMachineController = npcstateMachineController;
		_NPCvfxEffectMeshRenderers = NPCvfxEffectMeshRenderers;

		_NPCstateMachineController.OnNewNPCstate += HandleVFXeffect;
	}

	public void HandleVFXeffect(NPCstateTypes newNPCstate)
	{
		if (_NPClivingBeing.IsNPCdead && _NPClivingBeing.IsNPCuncoincous)
		{
			if (_currentVFXeffectCoroutine != null)
			{
				StopCoroutine(_currentVFXeffectCoroutine);
				_currentVFXeffectCoroutine = null;
				TurnVFXoff();
			}

			return;
		}
		if (newNPCstate == NPCstateTypes.ElectroShocked)
		{
			if (_currentVFXeffectCoroutine != null)
			{
				StopCoroutine(_currentVFXeffectCoroutine);
				_currentVFXeffectCoroutine = null;
			}

			_currentVFXeffectCoroutine = StartCoroutine(ElectrifyRoutine());
		}

		//Debug.Log(newNPCstate);
	}

	private void OnDestroy()
	{
		_NPCstateMachineController.OnNewNPCstate -= HandleVFXeffect;
	}

	private IEnumerator ElectrifyRoutine()
	{
		TurnVFXon();

		yield return new WaitForSeconds(2f);

		TurnVFXoff();
	}

	private void TurnVFXon()
	{
		foreach (var renderer in _NPCvfxEffectMeshRenderers)
		{
			renderer.enabled = true;
		}
	}

	private void TurnVFXoff()
	{
		foreach (var renderer in _NPCvfxEffectMeshRenderers)
		{
			renderer.enabled = false;
		}
	}
}