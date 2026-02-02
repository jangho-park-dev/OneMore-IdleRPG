using UnityEngine;

// 필요한 클래스에 상속시키면 싱글톤으로 사용할 수 있음
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T _instance;

	public static T Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = FindObjectOfType(typeof(T)) as T;

				if (_instance == null)
				{
					Debug.LogError("There's no active " + typeof(T) + " in this scene");
				}
			}

			return _instance;
		}
	}
}