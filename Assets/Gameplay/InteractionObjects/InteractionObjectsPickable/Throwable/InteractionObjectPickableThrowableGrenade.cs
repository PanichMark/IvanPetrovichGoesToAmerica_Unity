using UnityEngine;

public class InteractionObjectPickableThrowableGrenade : InteractionObjectPickableThrowableUndestructable
{
	[SerializeField] private float _explosionRadius;
	[SerializeField] private bool _explodeOnImpact;
}