using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(PanelRenderer))]
public class GameFlowUI : MonoBehaviour
{
    [SerializeField] private GameManager _gameManager;

    private PanelRenderer _panelRenderer;

    private VisualElement _victoryScreen;
    private VisualElement _gameOverScreen;

    private Button _victoryRestart;
    private Button _gameOverRestart;

    private List<VisualElement> _screens;

    private void Awake()
    {
        _panelRenderer = GetComponent<PanelRenderer>();
        _panelRenderer.RegisterUIReloadCallback(OnUIReload);
    }

    private void OnEnable()
    {
        _gameManager.OnGameEnded += RefreshScreens;
    }

    private void OnDisable()
    {
        _gameManager.OnGameEnded -= RefreshScreens;
    }

    private void OnDestroy()
    {
        if (_victoryRestart != null)
            _victoryRestart.clicked -= RestartGame;
        if (_gameOverRestart != null)
            _gameOverRestart.clicked -= RestartGame;

        if (_panelRenderer != null)
            _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
    }

    private void OnUIReload(PanelRenderer renderer, VisualElement root, int version)
    {
        // Unregister callbacks
        if (_victoryRestart != null)
            _victoryRestart.clicked -= RestartGame;
        if (_gameOverRestart != null)
            _gameOverRestart.clicked -= RestartGame;

        // Get new elements
        _victoryScreen = root.Q<VisualElement>("victory-screen");
        _gameOverScreen = root.Q<VisualElement>("game-over-screen");

        _victoryRestart = root.Q<Button>("victory-restart");
        _gameOverRestart = root.Q<Button>("game-over-restart");

        // Register callbacks
        _victoryRestart.clicked += RestartGame;
        _gameOverRestart.clicked += RestartGame;

        // Set screens
        _screens = new List<VisualElement> { _victoryScreen, _gameOverScreen };

        // Synchronize UI with current game state
        RefreshScreens(_gameManager.CurrentState);
    }

    private void RefreshScreens(GameState state)
    {
        if (_screens == null)
            return;

        HideAllScreens();

        switch (state)
        {
            case GameState.Victory:
                ShowScreen(_victoryScreen);
                break;
            case GameState.GameOver:
                ShowScreen(_gameOverScreen);
                break;
        }
    }

    private void ShowScreen(VisualElement screen)
    {
        screen.style.display = DisplayStyle.Flex;
    }

    private void HideScreen(VisualElement screen)
    {
        screen.style.display = DisplayStyle.None;
    }

    private void HideAllScreens()
    {
        foreach (VisualElement screen in _screens)
            HideScreen(screen);
    }

    private void RestartGame()
    {
        _gameManager.RestartGame();
    }
}
