using System;
using System.Collections;
using UnityEngine;

public class EnemyContorller : MonoBehaviour, IDamageable
{
	public event Action<DamageData> OnDamaged;
	public double MaxHp;
	public double CurrentHp;
	public EnemyHpUI HpUI;
	public DamageText DamageTextPrefab;
	public Transform DamageTextSpawnPoint;

	private Animator _animator;
	private float _enemyAnimationSpeed;
	private Vector3 _targetPos;
	private float _enemyDefense;

	void OnEnable()
	{
		GetComponent<EnemyContorller>().OnDamaged += HandleDamaged;
	}

	void OnDisable()
	{
		GetComponent<EnemyContorller>().OnDamaged -= HandleDamaged;
	}

	void Start()
	{
		GameObject obj = transform.GetChild(0).gameObject;
		_animator = obj.GetComponent<Animator>();

		MaxHp = 30.0 * 
			GameManager.Instance.StageMultiplier(GameManager.Instance.Stage) * 
			GameManager.Instance.RoundMultiplier(GameManager.Instance.Round);

		if (GameManager.Instance.Round == 10)	// 막라 hp 2배 보스느낌
			MaxHp *= 2.0;

		CurrentHp = MaxHp;

		SetEnemyAnimationSpeed(GameManager.Instance.Player.GetPlayerAnimationSpeed());

		GameManager.Instance.CurrentEnemy = this;
		_targetPos = new Vector3(0.5f, 0.45f, 0f);

		_enemyDefense = GameManager.Instance.EnemyDefense;
	}

	private void Update()
	{
		if (!GameManager.Instance.IsInBattle)
		{
			transform.Translate(Vector3.left * (_enemyAnimationSpeed + 1f) * Time.deltaTime);

			if (transform.position.x <= _targetPos.x)
			{
				GameManager.Instance.SetBattle(true);
				GameManager.Instance.StartPlayerAttack();
			}
		}
	}

	public void TakeDamage(DamageData data)
    {
		double finalDamage = CalculateFinalDamage(data);

		CurrentHp = Math.Max(0, CurrentHp - finalDamage);
		data.Amount = finalDamage;
		OnDamaged?.Invoke(data);
	}

	void HandleDamaged(DamageData data)
	{
		_animator.SetTrigger("3_Damaged");

		SpawnDamageText(data);

		HpUI.SetHp(CurrentHp, MaxHp);

		if (CurrentHp <= 0)
			StartCoroutine(Die());
	}

	private IEnumerator Die()
	{
		_animator.SetTrigger("4_Death");

		yield return new WaitForSeconds(1f / (_enemyAnimationSpeed * 2f));

		++GameManager.Instance.Round;
		if (GameManager.Instance.Round > 10)	// 10라운드 끝나면 다음 스테이지로
		{
			++GameManager.Instance.Stage;
			GameManager.Instance.EnemyDefense = 10f * GameManager.Instance.Stage;
			GameManager.Instance.Round = 1;
		}

		GameManager.Instance.StageText.text = 
			"stage " + GameManager.Instance.Stage.ToString() + 
			"-" + GameManager.Instance.Round.ToString();


		Destroy(gameObject);
		GameManager.Instance.SetBattle(false);
		GameManager.Instance.Player.PlayerMove(true);

		double coin = GameManager.Instance.RewardCoin *
				GameManager.Instance.StageMultiplier(GameManager.Instance.Stage) *
				GameManager.Instance.RoundMultiplier(GameManager.Instance.Round) *
				(double)GameManager.Instance.CoinGainMultiplier;
		GameManager.Instance.AddCoin(coin);
		SpawnManager.Instance.SpawnCoinFX();

		StartCoroutine(SpawnManager.Instance.SpawnEnemy());
	}

	private void SpawnDamageText(DamageData data)
	{
		DamageText dt = Instantiate(DamageTextPrefab, DamageTextSpawnPoint.position, Quaternion.identity);
		dt.Play(data);
	}

	public void SetEnemyAnimationSpeed(float speed)
	{
		_enemyAnimationSpeed = speed;
		_animator.speed = _enemyAnimationSpeed;
	}

	public double CalculateFinalDamage(DamageData data)
	{
		double ignore = Math.Clamp(data.DefenseIgnore, 0.0, 1.0);

		double effectiveDefense = _enemyDefense * (1.0 - ignore);
		double reduction = effectiveDefense / (effectiveDefense + 100.0);

		double finalDamage = data.Amount * (1.0 - reduction);
		return Math.Max(1.0, finalDamage);
	}
}
