using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : Singleton<GameManager>
{
	private bool _isInBattle;
	private Coroutine _coAutoAttack;
	private Coroutine _coGerateCPS;

	private double _coin;
	private float _characterAnimationSpeed;
	private float _playerAttackPower;
	private float _playerCriticalChance;
	private float _playerCriticalDamage;
	private float _playerDefenseIgnore;
	private double _rewardCoin;
	private double _coinGainMultiplier;
	private double _cps;

	private float _enemyDefense;


	public PlayerController Player;
	public EnemyContorller CurrentEnemy;
	public Text StageText;

	public int Stage { get; set; } = 1;
	public int Round { get; set; } = 1;

	public bool IsInBattle {  get { return _isInBattle; } }
	public double Coin { get { return _coin; } }
	public float BaseAnimationSpeed { get { return _characterAnimationSpeed; } }
	public float BasePlayerAttackPower { get { return _playerAttackPower; } }
	public float BasePlayerCriticalChance {  get { return _playerCriticalChance; } }
	public float BasePlayerCriticalDamage {  get { return _playerCriticalDamage; } }
	public float BasePlayerDefenseIgnore { get { return _playerDefenseIgnore; } }
	public float EnemyDefense { get { return _enemyDefense; } set { _enemyDefense = value; } }
	public double RewardCoin { get { return _rewardCoin; } set { _rewardCoin = value; } }
	public double CoinGainMultiplier {  get { return _coinGainMultiplier; } set { _coinGainMultiplier = value; } }
	public double CPS { get { return _cps; } set { _cps = value; } }

	private void Awake()
	{
		_isInBattle = false;
		StageText.text = "stage 1-1";

		_coin = 10000.0;

		_characterAnimationSpeed = 1f;
		_playerAttackPower = 10f;
		_playerCriticalChance = 0.15f;
		_playerCriticalDamage = 1.5f;
		_playerDefenseIgnore = 0.2f;

		_rewardCoin = 8.0;
		_coinGainMultiplier = 1f;

		_enemyDefense = 10 * Stage;

		_coGerateCPS = StartCoroutine(GenerateCPS());
	}

	private void OnDisable()
	{
		_isInBattle = false;
		if (_coAutoAttack != null)
			StopCoroutine(_coAutoAttack);
		if (_coGerateCPS != null)
			StopCoroutine(_coGerateCPS);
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
		_coin += coin;
		UIManager.Instance.CoinText.text = UIManager.Instance.NumberFormatter(_coin);
	}

	public void AddCharacterAnimationSpeed(float speed)
	{
		_characterAnimationSpeed += speed;
		
		Player.SetPlayerAnimationSpeed(_characterAnimationSpeed);
		CurrentEnemy.SetEnemyAnimationSpeed(_characterAnimationSpeed);
	}

	public double StageMultiplier(int stage)
	{
		return Math.Pow(1.18, stage);
	}

	public double RoundMultiplier(int round)
	{
		return 1.0 + round * 0.08;
	}

	public IEnumerator GenerateCPS()
	{
		while (true)
		{
			_coin += _cps;
			UIManager.Instance.CoinText.text = UIManager.Instance.NumberFormatter(_coin);
			if (_cps > 0)
				SpawnManager.Instance.SpawnCoinFX();
			yield return new WaitForSeconds(1f);
		}
	}
}
