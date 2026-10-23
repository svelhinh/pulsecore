using UnityEngine;

public enum GameState
{
    Playing,
    Victory,
    GameOver
}

public class GameManager : MonoBehaviour
{
    [SerializeField] private Health _playerHealth;
    [SerializeField] private WaveManager _waveManager;

    private GameState _currentState = GameState.Playing;

    public GameState CurrentState => _currentState;

    void OnEnable()
    {
        _playerHealth.OnDied += OnPlayerDied;
        _waveManager.OnAllWavesCompleted += OnAllWavesCompleted;
    }

    void OnDisable()
    {
        _playerHealth.OnDied -= OnPlayerDied;
        _waveManager.OnAllWavesCompleted -= OnAllWavesCompleted;
    }

    private void OnPlayerDied()
    {
        if (_currentState != GameState.Playing)
            return;

        _currentState = GameState.GameOver;

        Debug.Log("Game Over");
    }

    private void OnAllWavesCompleted()
    {
        if (_currentState != GameState.Playing)
            return;

        _currentState = GameState.Victory;

        Debug.Log("Victory");
    }
}
