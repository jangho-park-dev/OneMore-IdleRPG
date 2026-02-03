using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SoundManager : Singleton<SoundManager>
{
	public AudioSource BgmSource;
	public AudioSource ButtonClickSource;
	public AudioSource PlayerAttackSource;
	public AudioSource PlayerSkillAttackSource;

	private float _masterVolume = 0.2f;
	private float _bgmVolume = 0.2f;
	private float _sfxVolume = 0.3f;

	public float MasterVolume { get { return _masterVolume; } set { _masterVolume = value; ApplyVolume(); } }
	public float BgmVolume { get { return _bgmVolume; } set { _bgmVolume = value; ApplyVolume(); } }
	public float SfxVolume { get { return _sfxVolume; } set { _sfxVolume = value; ApplyVolume(); } }


	private void Awake()
	{
		DontDestroyOnLoad(this.gameObject);
		SceneManager.sceneLoaded += OnSceneLoaded;
	}

	private void OnDestroy()
	{
		SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		BindButtonSounds();
	}

	private void BindButtonSounds()
	{
		Button[] buttons = FindObjectsOfType<Button>(true);

		foreach (var btn in buttons)
		{
			btn.onClick.RemoveListener(PlayButtonClick); // 중복 방지
			btn.onClick.AddListener(PlayButtonClick);
		}

		ApplyVolume();
		PlayBgm(BgmSource.clip);
	}

	public void ApplyVolume()
	{
		BgmSource.volume = _masterVolume * _bgmVolume * 0.1f;

		ButtonClickSource.volume = _masterVolume * _sfxVolume * 3f;
		PlayerAttackSource.volume = _masterVolume * _sfxVolume * 3f;
	}

	public void PlayBgm(AudioClip clip)
	{
		if (clip == null) return;

		if (BgmSource.clip != clip)
			BgmSource.clip = clip;

		BgmSource.loop = true;
		BgmSource.Play();
	}

	public void StopBgm()
	{
		BgmSource.Stop();
	}


	public void PlayButtonClick()
	{
		ButtonClickSource.PlayOneShot(ButtonClickSource.clip, _masterVolume * _sfxVolume);
	}

	public void PlayPlayerAttack()
	{
		PlayerAttackSource.PlayOneShot(PlayerAttackSource.clip, _masterVolume * _sfxVolume);
	}

	public void PlayPlayerSkillAttack()
	{
		PlayerSkillAttackSource.PlayOneShot(PlayerSkillAttackSource.clip, _masterVolume * _sfxVolume);
	}
}
