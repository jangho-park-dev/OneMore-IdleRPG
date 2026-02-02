using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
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

	public float PlayerAttackPower { get { return _playerPower; } }
	public float PlayerCriticalChance { get { return _playerCriticalChance; } }
	public float PlayerCriticalDamage { get { return _playerCriticalDamage; } }
	public float PlayerDefenseIgnore { get { return _playerDefenseIgnore; } }

	private void Start()
	{
		_animator = gameObject.GetComponent<Animator>();

		SetPlayerAnimationSpeed(GameManager.Instance.BaseAnimationSpeed);

		_playerPower = GameManager.Instance.BasePlayerAttackPower;

		_playerCriticalChance = GameManager.Instance.BasePlayerCriticalChance;

		_playerCriticalDamage = GameManager.Instance.BasePlayerCriticalDamage;

		_playerDefenseIgnore = GameManager.Instance.BasePlayerDefenseIgnore;

		PlayerMove(true);
	}
	
	public void PlayerMove(bool state)
	{
		_animator.SetBool("1_Move", state);
	}

	public void Attack()
	{
		_animator.SetTrigger("2_Attack");
		SoundManager.Instance.PlayPlayerAttack();
	}

	public IEnumerator AutoAttack()
	{
		while (GameManager.Instance.IsInBattle)
		{
			if (GameManager.Instance.CurrentEnemy.CurrentHp <= 0f)
				yield break;

			_animator.speed = _playerAnimationSpeed;
			Attack();
			UseSkill();

			yield return new WaitForSeconds(1f / _playerAnimationSpeed);
		}
	}

	// 애니메이터 '02 Normal Attack' 15프레임에 추가됨
	// 다른 애니메이션에도 추가될 수 있음
	public void OnAttackHit()
	{
		if (!GameManager.Instance.IsInBattle)
			return;

		DamageToEnemy(0.0);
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

	public float GetPlayerAnimationSpeed()
	{
		return _playerAnimationSpeed;
	}

	public void AddPlayerCriticalChance(float criticalChance)
	{
		_playerCriticalChance += criticalChance;

		if (_playerCriticalChance >= 1f)
			UIManager.Instance.CriticalButton.interactable = false;
	}

	public void AddPlayerCiriticalDamage(float ciriticalDamage)
	{
		_playerCriticalDamage += ciriticalDamage;
	}

	public void AddPlayerDefenseIgnore(float defenseIgnore)
	{
		_playerDefenseIgnore += defenseIgnore;
	}

	public void AddPlayerCoinUp(double coinUp)
	{
		GameManager.Instance.CoinGainMultiplier *= coinUp;
	}

	private void UseSkill()
	{
		SkillButtonController sbc = UIManager.Instance.SkillButton.GetComponent<SkillButtonController>();
		if (sbc.IsCooltimeRunning)	return;


		DamageToEnemy(PlayerAttackPower * 3f);


		sbc.SkillCooltimeImage.gameObject.SetActive(true);
		sbc.StartCooltime();
		SoundManager.Instance.PlayPlayerSkillAttack();
		SpawnManager.Instance.SpawnSkillEffect();
	}

	private void DamageToEnemy(double additionalDamage)
	{
		EnemyContorller enemy = GameManager.Instance.CurrentEnemy;
		if (enemy == null)
			return;

		DamageData data = new DamageData
		{
			Amount = Random.Range(_playerPower, _playerPower + 10f),
			IsCritical = Random.value <= _playerCriticalChance,      // 크확
			DefenseIgnore = _playerDefenseIgnore
		};
		data.Amount += additionalDamage;

		// 크뎀 계수
		if (data.IsCritical)
			data.Amount *= _playerCriticalDamage;

		enemy.TakeDamage(data);
	}
}
