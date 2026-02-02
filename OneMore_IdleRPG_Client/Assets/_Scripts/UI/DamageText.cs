using UnityEngine;
using TMPro;
using DG.Tweening;

public class DamageText : MonoBehaviour
{
	public TMP_Text DamageTextPrefab;
	public float MoveY = 0.6f;
	public float duration = 0.8f;

	public void Play(DamageData data)
	{
		DamageTextPrefab.fontSize = data.IsCritical ? 40 : 30;
		DamageTextPrefab.color = data.IsCritical ? Color.red : Color.white;
		DamageTextPrefab.text = data.Amount.ToString("F2");

		Color color = DamageTextPrefab.color;
		color.a = 1f;
		DamageTextPrefab.color = color;

		transform.localScale = Vector3.one;
		
		Sequence seq = DOTween.Sequence();
		seq.Join(transform.DOMoveY(transform.position.y + MoveY, duration).SetEase(Ease.OutCubic));
		seq.Join(DamageTextPrefab.DOFade(0f, duration));

		seq.OnComplete(() =>
		{
			Destroy(gameObject);
		});
	}
}
