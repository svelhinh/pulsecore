using System.Collections.Generic;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] Enemy _meleePrefab;
    [SerializeField] Enemy _rangedPrefab;
    [SerializeField] List<Transform> _spawnPoints;
    [SerializeField] Transform _player;

    private List<Enemy> _activeEnemies = new List<Enemy>();


    private void Start()
    {
        SpawnWave();
    }

    private void SpawnWave()
    {
        var melee = Instantiate(_meleePrefab, _spawnPoints[0].position, Quaternion.identity);
        var melee2 = Instantiate(_meleePrefab, _spawnPoints[1].position, Quaternion.identity);
        var ranged = Instantiate(_rangedPrefab, _spawnPoints[2].position, Quaternion.identity);

        melee.Target = _player;
        melee2.Target = _player;
        ranged.Target = _player;

        _activeEnemies.Add(melee);
        _activeEnemies.Add(melee2);
        _activeEnemies.Add(ranged);

        foreach (var enemy in _activeEnemies)
        {
            enemy.OnDieEvent += OnEnemyDie;
        }
    }

    private void OnEnemyDie(Enemy enemy)
    {
        _activeEnemies.Remove(enemy);

        if (_activeEnemies.Count == 0)
        {
            Debug.Log("Wave completed");
        }
    }
}
