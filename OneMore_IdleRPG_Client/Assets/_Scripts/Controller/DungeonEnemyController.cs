using System;
using System.Collections;
using UnityEngine;

public class DungeonEnemyController : MonoBehaviour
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
		GetComponent<DungeonEnemyController>().OnDamaged += HandleDamaged;
	}

	void OnDisable()
	{
		GetComponent<DungeonEnemyController>().OnDamaged -= HandleDamaged;
	}

	void Start()
	{
		GameObject obj = transform.GetChild(0).gameObject;
		_animator = obj.GetComponent<Animator>();

		MaxHp = 30.0 *
			GameManager.Instance.StageMultiplier(DungeonGameManager.Instance.Stage) *
			GameManager.Instance.RoundMultiplier(DungeonGameManager.Instance.Round);

		if (DungeonGameManager.Instance.Round == 5)   // 막라 hp 2배 보스느낌
			MaxHp *= 2.0;

		CurrentHp = MaxHp;

		DungeonGameManager.Instance.CurrentEnemy = this;

		SetEnemyAnimationSpeed(GameManager.Instance.Player.GetPlayerAnimationSpeed() * 3f);

		_targetPos = DungeonGameManager.Instance.Player.transform.position + new Vector3(1f, 0f, 0f);

		_enemyDefense = DungeonGameManager.Instance.EnemyDefense;
	}

	private void Update()
	{
		if (!DungeonGameManager.Instance || !DungeonGameManager.Instance.isActiveAndEnabled ||
			!DungeonGameManager.Instance.DungeonStart)
			return;

		if (!DungeonGameManager.Instance.IsInBattle)
		{
			transform.Translate(Vector3.left * (_enemyAnimationSpeed + 1f) * Time.deltaTime);

			if (transform.position.x <= _targetPos.x)
			{
				DungeonGameManager.Instance.SetBattle(true);


				if (!DungeonGameManager.Instance.isActiveAndEnabled) return;
				DungeonGameManager.Instance.StartPlayerAttack();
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

		++DungeonGameManager.Instance.Round;
		if (DungeonGameManager.Instance.Round > 5)    // 5라운드 끝나면 다음 스테이지로
		{
			++DungeonGameManager.Instance.Stage;
			DungeonGameManager.Instance.EnemyDefense = 10f * DungeonGameManager.Instance.Stage;
			DungeonGameManager.Instance.Round = 0;	// slider value때문에 0으로 해놔야 됨
		}

		Destroy(gameObject);
		DungeonGameManager.Instance.SetBattle(false);
		DungeonGameManager.Instance.Player.PlayerMove(true);

		double coin = DungeonGameManager.Instance.RewardCoin *
				DungeonGameManager.Instance.StageMultiplier(DungeonGameManager.Instance.Stage) *
				DungeonGameManager.Instance.RoundMultiplier(DungeonGameManager.Instance.Round) *
				(double)DungeonGameManager.Instance.CoinGainMultiplier;

		DungeonGameManager.Instance.AddFinalRewardCoin(coin);

		UIManager.Instance.DungeonProgressSlider.value = (float)DungeonGameManager.Instance.Round / 5f;

		StartCoroutine(DungeonSpawnManager.Instance.SpawnEnemy());
	}

	// 렌더러 텍스처 컬링마스크에 맞춰야 됨 Dungeon으로
	private void SpawnDamageText(DamageData data)
	{
		DamageText dt = Instantiate(DamageTextPrefab, DamageTextSpawnPoint.position, Quaternion.identity);
		var transforms = dt.GetComponentsInChildren<Transform>(true);
		int dungeonLayer = LayerMask.NameToLayer("Dungeon");

		foreach (var t in transforms)
		{
			t.gameObject.layer = dungeonLayer;
		}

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
