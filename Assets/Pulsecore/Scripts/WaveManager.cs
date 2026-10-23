using UnityEngine;

public class WaveManager : MonoBehaviour
{
    [SerializeField] Enemy _meleePrefab;
    [SerializeField] Enemy _rangedPrefab;
    [SerializeField] Transform[] _spawnPoints;
    [SerializeField] Transform _player;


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
    }
}
