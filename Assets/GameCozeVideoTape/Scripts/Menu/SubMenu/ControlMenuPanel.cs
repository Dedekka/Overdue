using SaveLoadSystem;
using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ControlMenuPanel : IInitializable, IDisposable
{
    private Button _backButton;
    private Button _buttonSettings;
    private Button _buttonTutorial;

    private Button _buttonNewGame;
    private Button _buttonNewGameWarning;
    private Button _buttonWarningBack;
    private Button _buttonContinueGame;

    [Header("Panel")]
    private GameObject _mainMenu;
    private GameObject _backScreen;
    private GameObject _panelSettings;
    private GameObject _panelTutorial;
    private GameObject _panelWarning;
    private GamePadMenu _gamePadMenu;
    private GamePadSelecter _gamePadSelecter;

    private FileSaveLoadStrategy _fileSaveLoadStrategy;

    public ControlMenuPanel(DataMenuPanel dataMenuPanel, GamePadMenu gamePadMenu, GamePadSelecter gamePadSelecter, FileSaveLoadStrategy fileSaveLoadStrategy)
    {
        _buttonContinueGame = dataMenuPanel.ButtonContinueGame;
        _fileSaveLoadStrategy = fileSaveLoadStrategy;
        _backButton = dataMenuPanel.BackButton;
        _buttonSettings = dataMenuPanel.ButtonSettings;
        _buttonTutorial = dataMenuPanel.ButtonTutorial;
        _mainMenu = dataMenuPanel.MainMenu;
        _panelSettings = dataMenuPanel.PanelSettings;
        _panelTutorial = dataMenuPanel.PanelTutorial;
        _gamePadMenu = gamePadMenu;
        _gamePadSelecter = gamePadSelecter;

        _buttonNewGame = dataMenuPanel.ButtonNewGame;
        _buttonNewGameWarning = dataMenuPanel.ButtonNewGameWarning;
        _buttonWarningBack = dataMenuPanel.ButtonWarningBack;

        _panelWarning = dataMenuPanel.PanelWarning;
        _backScreen = dataMenuPanel.BackScreen;
    }

    public void Initialize()
    {
        _buttonContinueGame.onClick.AddListener(NewGame);
        _buttonNewGameWarning.onClick.AddListener(NewGame);
        _buttonNewGame.onClick.AddListener(TryNewGame);
        _buttonSettings.onClick.AddListener(() => ControlStatePanel(_panelSettings, 1));
        _buttonTutorial.onClick.AddListener(() => ControlStatePanel(_panelTutorial, 2));
        _backButton.onClick.AddListener(Back);
        _buttonWarningBack.onClick.AddListener(Back);
    }

    public void Dispose()
    {
        _buttonContinueGame.onClick.RemoveAllListeners();
        _buttonNewGameWarning.onClick.RemoveAllListeners();
        _buttonNewGame.onClick.RemoveAllListeners();
        _buttonSettings.onClick.RemoveAllListeners();
        _buttonTutorial.onClick.RemoveAllListeners();
        _backButton.onClick.RemoveAllListeners();
        _buttonWarningBack.onClick.RemoveAllListeners();
    }

    private void ControlStatePanel(GameObject currentPanel, int indexPanel)
    {
        _gamePadSelecter.ControlStatePanel(indexPanel);
        _mainMenu.gameObject.SetActive(false);
        _panelWarning.gameObject.SetActive(false);
        currentPanel.gameObject.SetActive(true);
        _backButton.gameObject.SetActive(true);
        _gamePadMenu.ActiveButton(indexPanel);
    }

    private void Back()
    {
        _gamePadSelecter.ControlStatePanel(0);
        _gamePadMenu.ActiveButton(0);
        _mainMenu.gameObject.SetActive(true);
        _panelSettings.gameObject.SetActive(false);
        _panelTutorial.gameObject.SetActive(false);
        _backButton.gameObject.SetActive(false);
        _panelWarning.SetActive(false);
    }

    private void TryNewGame()
    {
        if (_fileSaveLoadStrategy.CheckLoadSaveFile())
        {
            _panelWarning.SetActive(true);
            _mainMenu.SetActive(false);
            _gamePadMenu.ActiveButton(3);
        }
        else
        {
            _backScreen.SetActive(true);
        }
    }

    private void NewGame()
    {
        _backScreen.SetActive(true);
        _panelWarning.SetActive(false);
        _mainMenu.SetActive(false);
    }
}