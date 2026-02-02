using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class SkillButtonController : MonoBehaviour
{
	public Image SkillCooltimeImage;
	public TMP_Text SkillCooltimeText;

	private Coroutine _coCooltime;

	public bool IsCooltimeRunning => _coCooltime != null;

	private void Start()
	{
		Button button = GetComponent<Button>();
		button.interactable = false;
		SkillCooltimeText.text = "";
		SkillCooltimeImage.gameObject.SetActive(false);
	}

	public void StartCooltime()
	{
		if (_coCooltime != null)	return;

		_coCooltime = StartCoroutine(Cooltimer());
	}
	
	private IEnumerator Cooltimer()
	{
		float cooltime = 5f;
		float elapsed = 0f;

		while (elapsed < cooltime)
		{
			elapsed += Time.deltaTime;
			SkillCooltimeImage.fillAmount = 1f - (elapsed / cooltime);
			SkillCooltimeText.text = (cooltime - elapsed).ToString("F1");
			yield return null;
		}

		SkillCooltimeImage.fillAmount = 0f;
		SkillCooltimeText.text = "";
		UIManager.Instance.SkillButton.interactable = true;
		_coCooltime = null;
	}
}
