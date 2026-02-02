using UnityEngine;

public class DungeonWorldScroller : MonoBehaviour
{
	public float ScrollSpeed;
	public float ChunkWidth = 8f;   // left / right 간격
	public Transform Reference;     // 보통 Main Camera or Player

	private Transform[] _chunks;

	void Start()
	{
		int count = transform.childCount;
		_chunks = new Transform[count];

		for (int i = 0; i < count; i++)
		{
			_chunks[i] = transform.GetChild(i);
		}
	}

	void Update()
	{
		if (!DungeonGameManager.Instance.IsInBattle && DungeonGameManager.Instance.DungeonStart)
		{
			float finalSpeed = ScrollSpeed + DungeonGameManager.Instance.AnimationSpeed;

			// 이동
			for (int i = 0; i < _chunks.Length; i++)
			{
				_chunks[i].position += Vector3.left * finalSpeed * Time.deltaTime;
			}

			// 재배치
			for (int i = 0; i < _chunks.Length; i++)
			{
				if (_chunks[i].position.x < Reference.position.x - ChunkWidth)
				{
					Reposition(_chunks[i]);
				}
			}
		}
	}

	void Reposition(Transform target)
	{
		float rightMostX = _chunks[0].position.x;

		for (int i = 1; i < _chunks.Length; i++)
		{
			if (_chunks[i].position.x > rightMostX)
				rightMostX = _chunks[i].position.x;
		}

		target.position = new Vector3(rightMostX + ChunkWidth, target.position.y, target.position.z);
	}
}
