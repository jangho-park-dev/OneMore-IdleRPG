using UnityEngine.UI;
using TMPro;
using System;
using UnityEngine;

public class UIManager : Singleton<UIManager>
{
	// weapon button
	public Button PowerButton;
	public Button SpeedButton;
	public Button CriticalButton;
	public Button CriticalDamageButton;
	public Button DefenseIgonoreButton;
	public Button CoinUpButton;

	// menu button
	public Button InfoButton;
	public Button SettingsButton;
	public Button WeaponButton;
	public Button QuestButton;
	public Button DungeonButton;

	public Canvas DungeonCanvas;
	public GameObject DungeonWorld;

	// quest button
	public Button PotionQuestButton;
	public Button HerbQuestButton;
	public Button EquipmentQuestButton;

	// dungeon button
	public Button DungeonStartButton;
	public Button DungeonQuitButton;

	// dungeon slider
	public Slider DungeonTimerSlider;
	public Slider DungeonProgressSlider;

	// dungeon clear popup
	public GameObject DungeonClearPopup;
	public Button ContinueButton;

	// viewport object
	public GameObject WeaponShop;
	public GameObject QuestList;

	// weapon price text
	public TMP_Text PowerPriceText;
	public TMP_Text SpeedPriceText;
	public TMP_Text CriticalPriceText;
	public TMP_Text CriticalDamagePriceText;
	public TMP_Text DefenseIgnorePriceText;
	public TMP_Text CoinUpPriceText;
	public TMP_Text CoinText;

	// weapon level text
	public TMP_Text PowerLevelText;
	public TMP_Text SpeedLevelText;
	public TMP_Text CriticalLevelText;
	public TMP_Text CriticalDamageLevelText;
	public TMP_Text DefenseIgnoreLevelText;
	public TMP_Text CoinUpLevelText;

	// CPS : Coin Per Second
	public TMP_Text PotionQuestCPSText;
	public TMP_Text HerbQuestCPSText;
	public TMP_Text EquipmentQuestCPSText;
	public TMP_Text PotionQuestRequiredCoinText;
	public TMP_Text HerbQuestRequiredCoinText;
	public TMP_Text EquipmentQuestRequiredCoinText;

	public TMP_Text PotionQuestLevelText;
	public TMP_Text HerbQuestLevelText;
	public TMP_Text EquipmentQuestLevelText;

	// dungeon text
	public TMP_Text DungeonFinalRewardCoinText;

	// player information popup
	public GameObject PlayerInformationPopup;

	// player information text
	public TMP_Text PowerInfoText;
	public TMP_Text SpeedInfoText;
	public TMP_Text CriticalInfoText;
	public TMP_Text CriticalDamageInfoText;
	public TMP_Text DefenseIgnoreInfoText;
	public TMP_Text CoinUpInfoText;

	// settings popup
	public GameObject SettingsPopup;

	//settings popup buttons
	public Button SettingsCloseButton;
	public Button SettingsGameExitButton;
	public Button MasterMuteButton;
	public Button MasterUnmuteButton;
	public Button BgmMuteButton;
	public Button BgmUnmuteButton;
	public Button SfxMuteButton;
	public Button SfxUnmuteButton;

	// settings popup sliders
	public Slider MasterVolumeSlider;
	public Slider BgmVolumeSlider;
	public Slider SfxVolumeSlider;

	// skill cooltime button
	public Button SkillButton;

	// weapon
	private double _powerPrice;
	private double _speedPrice;
	private double _criticalPrice;
	private double _criticalDamagePrice;
	private double _defenseIgnorePrice;
	private double _coinUpPrice;

	private double _powerGrowth;
	private double _speedGrowth;
	private double _criticalGrowth;
	private double _criticalDamageGrowth;
	private double _defenseIgnoreGrowth;
	private double _coinUpGrowth;

	private int _powerLevel;
	private int _speedLevel;
	private int _criticalLevel;
	private int _criticalDamageLevel;
	private int _defenseIgnoreLevel;
	private int _coinUpLevel;

	// qeust
	private double _potionQuestPrice;
	private double _herbQuestPrice;
	private double _equipmentQuestPrice;

	private double _potionQuestGrowth;
	private double _herbQuestGrowth;
	private double _equipmentQuestGrowth;

	private int _potionQuestLevel;
	private int _herbQuestLevel;
	private int _equipmentQuestLevel;


	private float _elapsed;
	private float _duration;

	private void Start()
	{
		// weapon
		_powerPrice = 10.0;
		_speedPrice = 25.0;
		_criticalPrice = 40.0;
		_criticalDamagePrice = 30.0;
		_defenseIgnorePrice = 60.0;
		_coinUpPrice = 30.0;

		_powerGrowth = 1.15;
		_speedGrowth = 1.2;
		_criticalGrowth = 1.25;
		_criticalDamageGrowth = 1.22;
		_defenseIgnoreGrowth = 1.3;
		_coinUpGrowth = 1.08;

		_powerLevel = 0;
		_speedLevel = 0;
		_criticalLevel = 0;
		_criticalDamageLevel = 0;
		_defenseIgnoreLevel = 0;
		_coinUpLevel = 0;

		// qeust
		_potionQuestPrice = 20.0;
		_herbQuestPrice = 200.0;
		_equipmentQuestPrice = 2000.0;

		_potionQuestGrowth = 1.4;
		_herbQuestGrowth = 1.7;
		_equipmentQuestGrowth = 2.0;

		_potionQuestLevel = 0;
		_herbQuestLevel = 0;
		_equipmentQuestLevel = 0;

		// weapon + my coin text
		PowerPriceText.text = NumberFormatter(_powerPrice);
		SpeedPriceText.text = NumberFormatter(_speedPrice);
		CriticalPriceText.text = NumberFormatter(_criticalPrice);
		CriticalDamagePriceText.text = NumberFormatter(_criticalDamagePrice);
		DefenseIgnorePriceText.text = NumberFormatter(_defenseIgnorePrice);
		CoinUpPriceText.text = NumberFormatter(_coinUpPrice);
		CoinText.text = NumberFormatter(GameManager.Instance.Coin);

		PowerLevelText.text = "lv." + _powerLevel.ToString();
		SpeedLevelText.text = "lv." + _speedLevel.ToString();
		CriticalLevelText.text = "lv." + _criticalLevel.ToString();
		CriticalDamageLevelText.text = "lv." + _criticalDamageLevel.ToString();
		DefenseIgnoreLevelText.text = "lv." + _defenseIgnoreLevel.ToString();
		CoinUpLevelText.text = "lv." + _coinUpLevel.ToString();

		// quest text
		PotionQuestCPSText.text = NumberFormatter(GetCPSValue(GetUpgradePrice(_potionQuestPrice, _potionQuestGrowth, _potionQuestLevel)));
		HerbQuestCPSText.text = NumberFormatter(GetCPSValue(GetUpgradePrice(_herbQuestPrice, _herbQuestGrowth, _herbQuestLevel)));
		EquipmentQuestCPSText.text = NumberFormatter(GetCPSValue(GetUpgradePrice(_equipmentQuestPrice, _equipmentQuestGrowth, _equipmentQuestLevel)));

		PotionQuestRequiredCoinText.text = NumberFormatter(_potionQuestPrice);
		HerbQuestRequiredCoinText.text = NumberFormatter(_herbQuestPrice);
		EquipmentQuestRequiredCoinText.text = NumberFormatter(_equipmentQuestPrice);

		PotionQuestLevelText.text = "lv." + _potionQuestLevel.ToString();
		HerbQuestLevelText.text = "lv." + _herbQuestLevel.ToString();
		EquipmentQuestLevelText.text = "lv." + _equipmentQuestLevel.ToString();

		// viewport setup
		WeaponShop.SetActive(true);
		QuestList.SetActive(false);


		_elapsed = 0f;
		_duration = 15f;


		MasterVolumeSlider.onValueChanged.AddListener(OnMasterSliderChanged);
		BgmVolumeSlider.onValueChanged.AddListener(OnBgmSliderChanged);
		SfxVolumeSlider.onValueChanged.AddListener(OnSfxSliderChanged);
	}

	public void OnClickPowerButton()
	{
		if (GameManager.Instance.Coin >= GetUpgradePrice(_powerPrice, _powerGrowth, _powerLevel))
		{
			GameManager.Instance.Player.AddPlayerPower(2f);

			double price = GetUpgradePrice(_powerPrice, _powerGrowth, _powerLevel++);
			GameManager.Instance.AddCoin(-price);
			double nextPrice = GetUpgradePrice(_powerPrice, _powerGrowth, _powerLevel);
			PowerPriceText.text = NumberFormatter(nextPrice);
			PowerLevelText.text = "lv." + _powerLevel.ToString();
		}
	}

	public void OnClickSpeedButton()
	{
		if (GameManager.Instance.Coin >= GetUpgradePrice(_speedPrice, _speedGrowth, _speedLevel))
		{
			GameManager.Instance.AddCharacterAnimationSpeed(0.05f);

			double price = GetUpgradePrice(_speedPrice, _speedGrowth, _speedLevel++);
			GameManager.Instance.AddCoin(-price);
			double nextPrice = GetUpgradePrice(_speedPrice, _speedGrowth, _speedLevel);
			SpeedPriceText.text = NumberFormatter(nextPrice);
			SpeedLevelText.text = "lv." + _speedLevel.ToString();
		}
	}

	public void OnClickCriticalButton()
	{
		if (GameManager.Instance.Coin >= GetUpgradePrice(_criticalPrice, _criticalGrowth, _criticalLevel))
		{
			GameManager.Instance.Player.AddPlayerCriticalChance(0.02f);

			double price = GetUpgradePrice(_criticalPrice, _criticalGrowth, _criticalLevel++);
			GameManager.Instance.AddCoin(-price);
			double nextPrice = GetUpgradePrice(_criticalPrice, _criticalGrowth, _criticalLevel);
			CriticalPriceText.text = NumberFormatter(nextPrice);
			CriticalLevelText.text = "lv." + _criticalLevel.ToString();
		}
	}

	public void OnClickCriticalDamageButton()
	{
		if (GameManager.Instance.Coin >= GetUpgradePrice(_criticalDamagePrice, _criticalDamageGrowth, _criticalDamageLevel))
		{
			GameManager.Instance.Player.AddPlayerCiriticalDamage(0.1f);

			double price = GetUpgradePrice(_criticalDamagePrice, _criticalDamageGrowth, _criticalDamageLevel++);
			GameManager.Instance.AddCoin(-price);
			double nextPrice = GetUpgradePrice(_criticalDamagePrice, _criticalDamageGrowth, _criticalDamageLevel);
			CriticalDamagePriceText.text = NumberFormatter(nextPrice);
			CriticalDamageLevelText.text = "lv." + _criticalDamageLevel.ToString();
		}
	}

	public void OnClickDefenseIgnoreButton()
	{
		if (GameManager.Instance.Coin >= GetUpgradePrice(_defenseIgnorePrice, _defenseIgnoreGrowth, _defenseIgnoreLevel))
		{
			GameManager.Instance.Player.AddPlayerDefenseIgnore(0.03f);

			double price = GetUpgradePrice(_defenseIgnorePrice, _defenseIgnoreGrowth, _defenseIgnoreLevel++);
			GameManager.Instance.AddCoin(-price);
			double nextPrice = GetUpgradePrice(_defenseIgnorePrice, _defenseIgnoreGrowth, _defenseIgnoreLevel);
			DefenseIgnorePriceText.text = NumberFormatter(nextPrice);
			DefenseIgnoreLevelText.text = "lv." + _defenseIgnoreLevel.ToString();
		}
	}

	public void OnClickCoinUpButton()
	{
		if (GameManager.Instance.Coin >= GetUpgradePrice(_coinUpPrice, _coinUpGrowth, _coinUpLevel))
		{
			GameManager.Instance.Player.AddPlayerCoinUp(1.07);

			double price = GetUpgradePrice(_coinUpPrice, _coinUpGrowth, _coinUpLevel++);
			GameManager.Instance.AddCoin(-price);
			double nextPrice = GetUpgradePrice(_coinUpPrice, _coinUpGrowth, _coinUpLevel);
			CoinUpPriceText.text = NumberFormatter(nextPrice);
			CoinUpLevelText.text = "lv." + _coinUpLevel.ToString();
		}
	}

	public string NumberFormatter(double value)
	{
		if (value >= 1_000_000_000)
			return (value / 1_000_000_000d).ToString("0.###") + "B";
		if (value >= 1_000_000)
			return (value / 1_000_000d).ToString("0.###") + "M";
		if (value >= 1_000)
			return (value / 1_000d).ToString("0.###") + "K";

		return value.ToString("0");
	}

	private double GetUpgradePrice(double baseCost, double growth, int level)
	{
		return Math.Floor(baseCost * Math.Pow(growth, level));
	}

	public void OnClickWeaponButton()
	{
		if (!WeaponShop.activeSelf)
		{
			WeaponShop.SetActive(true);
			QuestList.SetActive(false);
		}
	}

	public void OnClickQuestButton()
	{
		if (!QuestList.activeSelf)
		{
			QuestList.SetActive(true);
			WeaponShop.SetActive(false);
		}
	}

	public void OnClickPotionQuestButton()
	{
		if (GameManager.Instance.Coin >= GetUpgradePrice(_potionQuestPrice, _potionQuestGrowth, _potionQuestLevel))
		{
			double price = GetUpgradePrice(_potionQuestPrice, _potionQuestGrowth, _potionQuestLevel++);
			GameManager.Instance.AddCoin(-price);
			GameManager.Instance.CPS += GetCPSValue(price);
			PotionQuestCPSText.text = NumberFormatter(GameManager.Instance.CPS) + "/1s";
			PotionQuestLevelText.text = "Lv." + _potionQuestLevel.ToString();

			double nextPrice = GetUpgradePrice(_potionQuestPrice, _potionQuestGrowth, _potionQuestLevel);
			PotionQuestRequiredCoinText.text = NumberFormatter(nextPrice);
		}
	}

	public void OnClickHerbQuestButton()
	{
		if (GameManager.Instance.Coin >= GetUpgradePrice(_herbQuestPrice, _herbQuestGrowth, _herbQuestLevel))
		{
			double price = GetUpgradePrice(_herbQuestPrice, _herbQuestGrowth, _herbQuestLevel++);
			GameManager.Instance.AddCoin(-price);
			GameManager.Instance.CPS += GetCPSValue(price);
			HerbQuestCPSText.text = NumberFormatter(GameManager.Instance.CPS) + "/1s";
			HerbQuestLevelText.text = "Lv." + _herbQuestLevel.ToString();

			double nextPrice = GetUpgradePrice(_herbQuestPrice, _herbQuestGrowth, _herbQuestLevel);
			HerbQuestRequiredCoinText.text = NumberFormatter(nextPrice);
		}
	}

	public void OnClickEquipmentQuestButton()
	{
		if (GameManager.Instance.Coin >= GetUpgradePrice(_equipmentQuestPrice, _equipmentQuestGrowth, _equipmentQuestLevel))
		{
			double price = GetUpgradePrice(_equipmentQuestPrice, _equipmentQuestGrowth, _equipmentQuestLevel++);
			GameManager.Instance.AddCoin(-price);
			GameManager.Instance.CPS += GetCPSValue(price);
			EquipmentQuestCPSText.text = NumberFormatter(GameManager.Instance.CPS) + "/1s";
			EquipmentQuestLevelText.text = "Lv." + _equipmentQuestLevel.ToString();

			double nextPrice = GetUpgradePrice(_equipmentQuestPrice, _equipmentQuestGrowth, _equipmentQuestLevel);
			EquipmentQuestRequiredCoinText.text = NumberFormatter(nextPrice);
		}
	}

	// GetUpgradePrice를 매개변수로
	public double GetCPSValue(double price)
	{
		return price / 10.0;
	}

	public void OnClickDungeonButton()
	{
		if (!DungeonWorld.activeSelf)
		{
			DungeonWorld.SetActive(true);
			DungeonCanvas.gameObject.SetActive(true);
		}
	}

	public void OnClickDungeonStartButton()
	{
		DungeonGameManager.Instance.DungeonStart = true;
		DungeonSpawnManager.Instance.StartSpawn();
		DungeonGameManager.Instance.Player.PlayerMove(true);
		DungeonStartButton.interactable = false;
	}

	public void OnClickDungeonQuitButton()
	{
		DungeonStartButton.interactable = true;
		DungeonGameManager.Instance.DungeonStart = false;
		DungeonTimerSlider.value = 0f;
		DungeonProgressSlider.value = 0f;
		_elapsed = 0f;
		DungeonWorld.SetActive(false);
		DungeonCanvas.gameObject.SetActive(false);
	}

	private void Update()
	{
		if (!DungeonWorld.gameObject.activeSelf)	return;

		// dungeon timer
		if (DungeonGameManager.Instance.DungeonStart)
		{
			_elapsed += Time.deltaTime;
			DungeonTimerSlider.value = _elapsed / _duration;

			if (DungeonTimerSlider.value >= 1f)
			{
				DungeonGameManager.Instance.AddCoin(DungeonGameManager.Instance.FinalRewardCoin);
				DungeonFinalRewardCoinText.text = NumberFormatter(DungeonGameManager.Instance.FinalRewardCoin);


				DungeonStartButton.interactable = true;
				DungeonGameManager.Instance.DungeonStart = false;
				DungeonTimerSlider.value = 0f;
				DungeonProgressSlider.value = 0f;
				_elapsed = 0f;
				DungeonWorld.SetActive(false);
				DungeonCanvas.gameObject.SetActive(false);

				DungeonClearPopup.gameObject.SetActive(true);
			}
		}
	}

	public void OnClickContinueButton()
	{
		DungeonClearPopup.gameObject.SetActive(false);
	}

	public void OnClickInfoButton()
	{
		PlayerInformationPopup.SetActive(true);
		PowerInfoText.text = "Power : " + NumberFormatter(GameManager.Instance.Player.PlayerAttackPower);
		SpeedInfoText.text = "Speed : " + NumberFormatter(GameManager.Instance.Player.GetPlayerAnimationSpeed()) + "s";
		CriticalInfoText.text = "Critical Chance : " + (GameManager.Instance.Player.PlayerCriticalChance * 100f).ToString("0.##") + "%";
		CriticalDamageInfoText.text = "Critical Damage : " + (GameManager.Instance.Player.PlayerCriticalDamage * 100f).ToString("0.##") + "%";
		DefenseIgnoreInfoText.text = "Defense Ignore : " + (GameManager.Instance.Player.PlayerDefenseIgnore * 100f).ToString("0.##") + "%";
		CoinUpInfoText.text = "Coin Up : " + (GameManager.Instance.CoinGainMultiplier * 100f).ToString("0.##") + "%";
	}

	public void OnClickInfoCloseButton()
	{
		PlayerInformationPopup.SetActive(false);
	}

	public void OnClickSettingsButton()
	{
		SettingsPopup.SetActive(true);

		MasterVolumeSlider.value = SoundManager.Instance.MasterVolume;
		BgmVolumeSlider.value = SoundManager.Instance.BgmVolume;
		SfxVolumeSlider.value = SoundManager.Instance.SfxVolume;
	}

	public void OnClickSettingsCloseButton()
	{
		SettingsPopup.SetActive(false);
	}

	public void OnClickSettingsGameExitButton()
	{
		Application.Quit();
	}

	public void OnClickMasterMuteButton()
	{
		MasterVolumeSlider.value = 0f;
		SoundManager.Instance.MasterVolume = 0f;
	}

	public void OnClickMasterUnmuteButton()
	{
		MasterVolumeSlider.value = 1f;
		SoundManager.Instance.MasterVolume = 1f;
	}

	public void OnClickBgmMuteButton()
	{
		BgmVolumeSlider.value = 0f;
		SoundManager.Instance.BgmVolume = 0f;
	}

	public void OnClickBgmUnmuteButton()
	{
		BgmVolumeSlider.value = 1f;
		SoundManager.Instance.BgmVolume = 1f;
	}

	public void OnClickSfxMuteButton()
	{
		SfxVolumeSlider.value = 0f;
		SoundManager.Instance.SfxVolume = 0f;
	}

	public void OnClickSfxUnmuteButton()
	{
		SfxVolumeSlider.value = 1f;
		SoundManager.Instance.SfxVolume = 1f;
	}

	public void OnMasterSliderChanged(float value)
	{
		MasterVolumeSlider.value = value;
		SoundManager.Instance.MasterVolume = value;
	}

	public void OnBgmSliderChanged(float value)
	{
		BgmVolumeSlider.value = value;
		SoundManager.Instance.BgmVolume = value;
	}

	public void OnSfxSliderChanged(float value)
	{
		SfxVolumeSlider.value = value;
		SoundManager.Instance.SfxVolume = value;
	}

	//public void OnClickSkillButton()
	//{
	//	SoundManager.Instance.PlayPlayerSkillAttack();
	//	SpawnManager.Instance.SpawnSkillEffect();

	//	SkillButton.interactable = false;
	//	SkillButtonController sbc = SkillButton.GetComponent<SkillButtonController>();
	//	sbc.SkillCooltimeImage.gameObject.SetActive(true);
	//	sbc.StartCooltime();
	//}
}
