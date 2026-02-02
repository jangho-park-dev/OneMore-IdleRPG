using System.Collections;
using UnityEngine;

public class DungeonPlayerController : MonoBehaviour
{
	// 1_Move : Bool
	// 2_Attack : Trigger
	// 3_Damaged : Trigger
	// 4_Death : Trigger
	// 5_Debuff : Bool
	// 6_Other : Trigger
	// isDeath : Bool
	private Animator _animator;
	private float _playerPower;
	private float _playerAnimationSpeed;
	private float _playerCriticalChance;
	private float _playerCriticalDamage;
	private float _playerDefenseIgnore;

	private void OnEnable()
	{
		_animator = gameObject.GetComponent<Animator>();

		SetPlayerAnimationSpeed(GameManager.Instance.Player.GetPlayerAnimationSpeed() * 3f);

		_playerPower = GameManager.Instance.Player.PlayerAttackPower;

		_playerCriticalChance = GameManager.Instance.Player.PlayerCriticalChance;

		_playerCriticalDamage = GameManager.Instance.Player.PlayerCriticalDamage;

		_playerDefenseIgnore = GameManager.Instance.Player.PlayerDefenseIgnore;
	}

	private void OnDisable()
	{
		
	}

	public void PlayerMove(bool state)
	{
		_animator.SetBool("1_Move", state);
	}

	public void Attack()
	{
		_animator.SetTrigger("2_Attack");
	}

	public IEnumerator AutoAttack()
	{
		while (DungeonGameManager.Instance.IsInBattle)
		{
			if (DungeonGameManager.Instance.CurrentEnemy.CurrentHp <= 0f)
				yield break;

			_animator.speed = _playerAnimationSpeed;
			Attack();

			yield return new WaitForSeconds(1f / _playerAnimationSpeed);
		}
	}

	// 애니메이터 '02 Normal Attack' 15프레임에 추가됨
	// 다른 애니메이션에도 추가될 수 있음
	public void OnAttackHit()
	{
		if (!DungeonGameManager.Instance.IsInBattle)
			return;

		DungeonEnemyController enemy = DungeonGameManager.Instance.CurrentEnemy;
		if (enemy == null)
			return;

		DamageData data = new DamageData
		{
			Amount = Random.Range(_playerPower, _playerPower + 10f),
			IsCritical = Random.value <= _playerCriticalChance,      // 크확
			DefenseIgnore = _playerDefenseIgnore
		};

		// 크뎀 계수
		if (data.IsCritical)
			data.Amount *= _playerCriticalDamage;

		enemy.TakeDamage(data);
	}

	public void AddPlayerPower(float power)
	{
		_playerPower += power;
	}

	public void SetPlayerAnimationSpeed(float speed)
	{
		_playerAnimationSpeed = speed;
		_animator.speed = _playerAnimationSpeed;
	}
}
