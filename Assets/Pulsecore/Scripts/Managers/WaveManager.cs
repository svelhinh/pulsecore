using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System;

public class WaveManager : MonoBehaviour
{
    [Header("Enemies")]
    [SerializeField] Enemy _meleePrefab;
    [SerializeField] Enemy _rangedPrefab;
    [SerializeField] List<Transform> _spawnPoints;

    [Header("Player")]
    [SerializeField] Transform _player;

    [Header("Wave")]
    [SerializeField] int _totalWaves = 3;
    [SerializeField] float _timeBetweenWaves = 3f;

    // Waves
    public event Action OnWaveChanged;
    public event Action OnAllWavesCompleted;
    private int _currentWave = 0;

    public int CurrentWave => _currentWave;
    public int TotalWaves => _totalWaves;

    // Enemies
    private List<Enemy> _activeEnemies = new List<Enemy>();
    public int ActiveEnemiesCount => _activeEnemies.Count;
    public event Action OnEnemiesCountChanged;


    private void Start()
    {
        SpawnWave();
    }

    private void SpawnEnemy(Enemy prefab, Transform spawnPoint)
    {
        var enemy = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        enemy.Target = _player;
        _activeEnemies.Add(enemy);
        enemy.OnDieEvent += OnEnemyDie;
    }

    private void SpawnWave()
    {
        int meleeCount = 2 + _currentWave;
        int rangedCount = 1 + _currentWave;

        for (int i = 0; i < meleeCount; i++)
        {
            int spawnIndex = i % _spawnPoints.Count;
            SpawnEnemy(_meleePrefab, _spawnPoints[spawnIndex]);
        }

        for (int i = 0; i < rangedCount; i++)
        {
            int spawnIndex = (meleeCount + i) % _spawnPoints.Count;
            SpawnEnemy(_rangedPrefab, _spawnPoints[spawnIndex]);
        }

        _currentWave++;
        OnWaveChanged?.Invoke();
        OnEnemiesCountChanged?.Invoke();
    }

    private IEnumerator StartNextWave()
    {
        yield return new WaitForSeconds(_timeBetweenWaves);

        SpawnWave();
    }

    private void OnEnemyDie(Enemy enemy)
    {
        enemy.OnDieEvent -= OnEnemyDie;
        _activeEnemies.Remove(enemy);
        OnEnemiesCountChanged?.Invoke();

        if (_activeEnemies.Count == 0)
        {
            if (_currentWave < _totalWaves)
            {
                StartCoroutine(StartNextWave());
            }
            else
            {
                Debug.Log("All waves completed");
                OnAllWavesCompleted?.Invoke();
            }
        }
    }
}
