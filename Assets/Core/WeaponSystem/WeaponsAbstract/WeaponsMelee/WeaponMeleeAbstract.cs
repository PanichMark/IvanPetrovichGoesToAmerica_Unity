using System.Collections;
using UnityEngine;

public abstract class WeaponMeleeAbstract : WeaponAbstract
{
	protected GameObject _attackPoint;

	protected float _capsuleHeight;
	protected float _capsuleRadius;
	protected float _forwardOffset;
	public abstract float MeleeAttackDelay { get; }
	protected Coroutine _currentWeaponPlayerMeleeAttackRoutine;
	protected Coroutine _currentWeaponNPCMeleeAttackRoutine;
	abstract public WeaponsMeleeTypes WeaponMeleeType {  get; }

	public override void InitializeWeaponPlayer()
	{
		_attackPoint = ServiceLocator.Resolve(ServiceLocatorPlayerGameObjectsEnum.Player);
		
		InitializeWeaponMeleePlayer();
	}

	public override void InitializeWeaponNPC(Transform NPCweaponRangedAttackPoint)
	{
		_attackPoint = NPCweaponRangedAttackPoint.gameObject;

		InitializeWeaponMeleeNPC();
	}

	public override void WeaponPlayerAttack()
	{
		if (IsWeaponAttacking)
		{
			Debug.Log("Already attacking melee");
			return;
		}

		if (IsWeaponAuto)
		{
			IsWeaponAttacking = true;
			StartAutoAttackingWeaponPlayer();
		}
		else
		{
			IsWeaponAttacking = true;
			StartCoroutine(SingleMeleeWeaponAttackPlayer());
		}
	}

	public override void WeaponNPCattack()
	{
		//Debug.Log(NPCmagazineAmmoCurrent);
		if (IsWeaponAttacking == false)
		{
			IsWeaponAttacking = true;
			StartCoroutine(SingleMeleeWeaponAttackNPC());
			//Debug.Log("TRY COURUTINE");
		}
	}

	public override void StartAutoAttackingWeaponPlayer()
	{
		if (IsWeaponPlayerAutoAttacking)
		{
			return;
		}

		IsWeaponPlayerAutoAttacking = true;
		if (_currentWeaponPlayerAutoAttackCourutine == null)
		{
			_currentWeaponPlayerAutoAttackCourutine = StartCoroutine(AutoAttackWeaponPlayerCourutine());
		}
	}

	public override void StopAutoAttackingWeaponPlayer()
	{
		IsWeaponPlayerAutoAttacking = false;
		if (_currentWeaponPlayerAutoAttackCourutine != null)
		{
			_weaponAudioSource.Stop();

			if (IsWeaponAuto == true)
			{
				IsWeaponAttacking = false;
			}

			StopCoroutine(_currentWeaponPlayerAutoAttackCourutine);
			_currentWeaponPlayerAutoAttackCourutine = null;
		}
	}

	public override IEnumerator AutoAttackWeaponPlayerCourutine()
	{
		while (IsWeaponPlayerAutoAttacking)
		{
			StartCoroutine(SingleMeleeWeaponAttackPlayer());

			yield return new WaitForSeconds(WeaponAttackSpeedRate);
		}


		_currentWeaponPlayerAutoAttackCourutine = null;
	}

	protected virtual IEnumerator SingleMeleeWeaponAttackPlayer()
	{
		StartCoroutine(DelayAttackSound());

		_currentWeaponPlayerMeleeAttackRoutine = StartCoroutine(_playerWeaponAnimationController.WeaponFullArmAttackAnimation(this, true));

		Vector3 startPoint = _attackPoint.transform.position + _attackPoint.transform.forward * _forwardOffset;
		Vector3 endPoint = startPoint + _attackPoint.transform.up * _capsuleHeight;

		RaycastHit[] hits = Physics.CapsuleCastAll(startPoint, endPoint, _capsuleRadius, _attackPoint.transform.forward, 0f);

		foreach (RaycastHit hit in hits)
		{
			if (hit.collider.gameObject == _attackPoint)
				continue;

			if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
			{
				StartCoroutine(DelayMeleeAttackDamageable(damageable, MeleeAttackDelay));
			}
		}

		yield return _currentWeaponPlayerMeleeAttackRoutine;

		if (IsWeaponAuto == false)
		{
			IsWeaponAttacking = false;
		}

		_currentWeaponPlayerMeleeAttackRoutine = null;
	}

	protected virtual IEnumerator SingleMeleeWeaponAttackNPC()
	{
		StartCoroutine(DelayAttackSound());

		_currentWeaponNPCMeleeAttackRoutine = StartCoroutine(_weaponAnimationOuter.NPCattackAnimation(this));

		Vector3 startPoint = _attackPoint.transform.position + _attackPoint.transform.forward * _forwardOffset;
		Vector3 endPoint = startPoint + _attackPoint.transform.up * _capsuleHeight;

		RaycastHit[] hits = Physics.CapsuleCastAll(startPoint, endPoint, _capsuleRadius, _attackPoint.transform.forward, 0f);

		foreach (RaycastHit hit in hits)
		{
			if (hit.collider.gameObject == _attackPoint)
				continue;

			if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
			{
				if (_isWeaponPlayer == false && damageable != _NPCuser.GetComponent<IDamageable>())
				{
					StartCoroutine(DelayMeleeAttackDamageable(damageable, MeleeAttackDelay));
				}
			}
		}

		yield return _currentWeaponNPCMeleeAttackRoutine;

		if (IsWeaponAuto == false)
		{
			IsWeaponAttacking = false;
		}

		_currentWeaponNPCMeleeAttackRoutine = null;
	}

	protected IEnumerator DelayMeleeAttackDamageable(IDamageable target, float delayTime)
	{
		//Debug.Log("DELAY!");
		yield return new WaitForSeconds(delayTime);
		target.TakeDamage(_weaponDamage);

	}

	protected virtual IEnumerator DelayAttackSound()
	{
		yield return null;
	}

	protected IEnumerator DelayMeleeAttackBreakable(IBreakable target, float delayTime)
	{
		yield return new WaitForSeconds(delayTime);
		target.TakeBreakDamage(_weaponDamage);
	}

	protected abstract void InitializeWeaponMeleePlayer();

	protected virtual void InitializeWeaponMeleeNPC()
	{

	}
}