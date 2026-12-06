using System.Collections;
using UnityEngine;

public class InteractionObjectPickableNonThrowableMusicalInstrument : InteractionObjectPickableNonThrowableAbstract
{
	[Header("Musical Instrument")]
	[SerializeField] private float AnimationDuration;
	private const float TargetWeight = 100f;
	private Coroutine _currentMuscialInstrumentCourutine;

	 //= 0.604f;

	private SkinnedMeshRenderer _SkinnedMeshRenderer;
	private float _animationStartTime;

	public override void PickUpObject(bool isPickedUpByLoadSafeFile)
	{
		base.PickUpObject(isPickedUpByLoadSafeFile);
		_animationStartTime = Time.time;
		_currentMuscialInstrumentCourutine = StartCoroutine(PlayMusicalInstrumentBlendShapeAnimation());
	}

	public override void DropOffObject()
	{
		base.DropOffObject();
		StopCoroutine(_currentMuscialInstrumentCourutine);
		SetMusicalInstrumentBlendShape(0f);
		
	}


	private IEnumerator PlayMusicalInstrumentBlendShapeAnimation()
	{
		while (IsObjectPickedUp)
		{
			float phase = Mathf.PingPong(Time.time - _animationStartTime, AnimationDuration) / AnimationDuration;
			SetMusicalInstrumentBlendShape(Mathf.Lerp(0f, TargetWeight, phase));
			yield return null;
		}
	}

	private void SetMusicalInstrumentBlendShape(float weight)
	{
		_SkinnedMeshRenderer.SetBlendShapeWeight(0, weight);
	}

	protected override void InitializePickable()
	{
		base.InitializePickable();

		_SkinnedMeshRenderer = GetComponent<SkinnedMeshRenderer>();
	}
}