using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class TitleSceneStartButtonController : MonoBehaviour
{
	private void Start()
	{
		Button button = gameObject.GetComponent<Button>();
		button.onClick.AddListener(OnClickGameStartButton);
	}

	private void OnClickGameStartButton()
	{
		SceneManager.LoadScene("GameScene");
	}
}
