using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHpUI : MonoBehaviour
{
	public Image FillImage;
	public TMP_Text RemainHpText;

	void Start()
	{
		transform.localPosition = new Vector3(0, 1f, 0);
		transform.localRotation = Quaternion.identity;

		RemainHpText.text = GameManager.Instance.CurrentEnemy.MaxHp.ToString("F2");
	}

	public void SetHp(double current, double max)
	{
		FillImage.fillAmount = (float)(current / max);

		RemainHpText.text = current.ToString("F2");
	}
}
