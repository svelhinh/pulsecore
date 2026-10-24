using UnityEngine;
using UnityEngine.InputSystem;

public enum GameState
{
    Playing,
    Victory,
    GameOver
}

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
                Debug.LogError("GameManager is NULL");

            return _instance;
        }
    }

    [SerializeField] private Health _playerHealth;
    [SerializeField] private WaveManager _waveManager;
    [SerializeField] private PlayerInput _playerInput;

    private GameState _currentState = GameState.Playing;

    public GameState CurrentState => _currentState;

    private void Awake()
    {
        _instance = this;
    }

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
        EndGame(GameState.GameOver);
    }

    private void OnAllWavesCompleted()
    {
        EndGame(GameState.Victory);
    }

    private void EndGame(GameState state)
    {
        if (_currentState != GameState.Playing)
            return;

        _currentState = state;

        _playerInput.DeactivateInput();
        Time.timeScale = 0f;

        switch (state)
        {
            case GameState.Victory:
                Debug.Log("Victory");
                break;
            case GameState.GameOver:
                Debug.Log("Game Over");
                break;
        }
    }
}
