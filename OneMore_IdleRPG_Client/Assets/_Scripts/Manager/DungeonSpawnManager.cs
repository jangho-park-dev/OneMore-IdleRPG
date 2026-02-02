using System.Collections;
using UnityEngine;

public class DungeonSpawnManager : Singleton<DungeonSpawnManager>
{
	public GameObject[] Enemies;

	private Transform _spawnPoint;
	private Coroutine _coSpawnEnemy;

	private void OnEnable()
	{
		_spawnPoint = transform.GetChild(0);
	}

	private void OnDisable()
	{
		if (_coSpawnEnemy != null)
		{
			StopCoroutine(_coSpawnEnemy);
			_coSpawnEnemy = null;
		}
	}

	public IEnumerator SpawnEnemy()
	{
		int idx = (DungeonGameManager.Instance.Stage - 1) % Enemies.Length;

		GameObject enemy = Instantiate(Enemies[idx], _spawnPoint.position, Quaternion.identity);

		yield return null;
	}

	public void StartSpawn()
	{
		_coSpawnEnemy = StartCoroutine(SpawnEnemy());
	}
}
