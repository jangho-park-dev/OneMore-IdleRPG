using System.Collections;
using UnityEngine;
using DG.Tweening;

public class SpawnManager : Singleton<SpawnManager>
{
	public GameObject[] Enemies;
	public GameObject CoinPrefab;
	public RectTransform CoinImage;
	public GameObject SkillEffect;

	private Transform _spawnPoint;


	void Start()
	{
		_spawnPoint = transform.GetChild(0);

		StartCoroutine(SpawnEnemy());
	}

	public IEnumerator SpawnEnemy()
	{
		int idx = (GameManager.Instance.Stage - 1) % Enemies.Length;

		GameObject enemy = Instantiate(Enemies[idx], _spawnPoint.position, Quaternion.identity);

		yield return null;
	}

	public void SpawnCoinFX()
	{
		// CoinImage와 같은 부모(Canvas 하위)
		GameObject fx = Instantiate(CoinPrefab, CoinImage.parent);

		RectTransform rt = fx.GetComponent<RectTransform>();
		CanvasGroup cg = fx.GetComponent<CanvasGroup>();

		// CoinImage 위치에서 시작
		rt.anchoredPosition = CoinImage.anchoredPosition;
		rt.localScale = Vector3.one;
		cg.alpha = 1f;

		Sequence seq = DOTween.Sequence();

		seq.Append(rt.DOAnchorPosY(rt.anchoredPosition.y + 30f, 0.8f).SetEase(Ease.OutCubic));

		seq.Join(rt.DOLocalRotate(new Vector3(0, 360f, 0), 0.8f, RotateMode.FastBeyond360)	);

		seq.Join(cg.DOFade(0f, 0.8f).SetEase(Ease.InQuad));

		seq.OnComplete(() =>
		{
			Destroy(fx);
		});
	}

	public void SpawnSkillEffect()
	{
		Vector3 spawnPos = GameManager.Instance.CurrentEnemy.transform.position;
		spawnPos += Vector3.up * 0.5f;
		Instantiate(SkillEffect, spawnPos, Quaternion.identity);
	}
}
