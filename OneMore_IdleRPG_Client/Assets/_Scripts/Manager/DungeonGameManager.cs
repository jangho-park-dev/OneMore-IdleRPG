using System;
using UnityEngine;

public class DungeonGameManager : Singleton<DungeonGameManager>
{
	private bool _isInBattle;
	private Coroutine _coAutoAttack;

	private float _characterAnimationSpeed;
	private float _playerAttackPower;
	private float _playerCriticalChance;
	private float _playerCriticalDamage;
	private float _playerDefenseIgnore;
	private double _rewardCoin;
	private double _coinGainMultiplier;

	private float _enemyDefense;
	private bool _dungeonStart;
	private double _finalRewardCoin;


	public DungeonPlayerController Player;
	public DungeonEnemyController CurrentEnemy;

	public int Stage { get; set; } = 1;
	public int Round { get; set; } = 0;

	public bool IsInBattle { get { return _isInBattle; } }
	public float AnimationSpeed { get { return _characterAnimationSpeed; } }
	public float PlayerAttackPower { get { return _playerAttackPower; } }
	public float PlayerCriticalChance { get { return _playerCriticalChance; } }
	public float PlayerCriticalDamage { get { return _playerCriticalDamage; } }
	public float PlayerDefenseIgnore { get { return _playerDefenseIgnore; } }
	public float EnemyDefense { get { return _enemyDefense; } set { _enemyDefense = value; } }
	public double RewardCoin { get { return _rewardCoin; } set { _rewardCoin = value; } }
	public double CoinGainMultiplier { get { return _coinGainMultiplier; } set { _coinGainMultiplier = value; } }
	public bool DungeonStart { get { return _dungeonStart; } set { _dungeonStart = value; } }
	public double FinalRewardCoin { get { return _finalRewardCoin; } set { _finalRewardCoin = value; } }

	private void OnEnable()
	{
		_isInBattle = false;

		_characterAnimationSpeed = GameManager.Instance.Player.GetPlayerAnimationSpeed() * 3f;
		_playerAttackPower = GameManager.Instance.Player.PlayerAttackPower;
		_playerCriticalChance = GameManager.Instance.Player.PlayerCriticalChance;
		_playerCriticalDamage = GameManager.Instance.Player.PlayerAttackPower;
		_playerDefenseIgnore = GameManager.Instance.Player.PlayerAttackPower;

		_rewardCoin = GameManager.Instance.RewardCoin / 3.0;
		_coinGainMultiplier = GameManager.Instance.CoinGainMultiplier;

		_enemyDefense = GameManager.Instance.EnemyDefense;

		_finalRewardCoin = 0.0;
	}

	private void OnDisable()
	{
		_isInBattle = false;
		if (_coAutoAttack != null)
			StopCoroutine(_coAutoAttack);

		if (CurrentEnemy != null)
		{
			Destroy(CurrentEnemy.gameObject);
			CurrentEnemy = null;
		}
	}

	public void SetBattle(bool state)
	{
		_isInBattle = state;
	}

	public void StartPlayerAttack()
	{
		Player.PlayerMove(false);
		_coAutoAttack = StartCoroutine(Player.AutoAttack());
	}

	public void AddCoin(double coin)
	{
		GameManager.Instance.AddCoin(coin);
		UIManager.Instance.CoinText.text = UIManager.Instance.NumberFormatter(GameManager.Instance.Coin);
	}

	public void AddFinalRewardCoin(double coin)
	{
		_finalRewardCoin += coin;
	}

	public double StageMultiplier(int stage)
	{
		return Math.Pow(1.18, stage);
	}

	public double RoundMultiplier(int round)
	{
		return 1.0 + round * 0.08;
	}
}
