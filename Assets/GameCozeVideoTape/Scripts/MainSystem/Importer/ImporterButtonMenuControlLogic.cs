using SaveLoadSystem;
using System;
using UnityEngine.UI;
using Zenject;

public class ImporterButtonMenuControlLogic : IInitializable, IDisposable
{
    private Button _buttonContinueGame;
    private Button _buttonNewGame;
    private Button _buttonExit;
    private Button _buttonFeedbackMenu;
    private Button _buttonNewGameWarning;
    private ControlLogic _controlLogic;
    private ControlSettings _controlSettings;
    private FileSaveLoadStrategy _fileSaveLoadStrategy;

    public ImporterButtonMenuControlLogic(ControlLogic controlLogic, Button buttonNewGame, Button buttonExit, Button buttonFeedbackMenu, Button buttonContinueGame, Button buttonNewGameWarning, ControlSettings controlSettings, FileSaveLoadStrategy fileSaveLoadStrategy)
    {
        _buttonNewGameWarning = buttonNewGameWarning;
        _fileSaveLoadStrategy = fileSaveLoadStrategy;
        _controlSettings = controlSettings;
        _buttonContinueGame = buttonContinueGame;
        _controlLogic = controlLogic;
        _buttonNewGame = buttonNewGame;
        _buttonExit = buttonExit;
        _buttonFeedbackMenu = buttonFeedbackMenu;
    }

    public void Initialize()
    {
        _buttonNewGameWarning.onClick.AddListener(NewGame);
        _buttonNewGame.onClick.AddListener(TryNewGame);
        _buttonExit.onClick.AddListener(Exit);
        _buttonFeedbackMenu.onClick.AddListener(FeedbackMenu);
        _buttonContinueGame.onClick.AddListener(ContinueGame);
    }

    public void Dispose()
    {
        _buttonNewGameWarning.onClick.RemoveAllListeners();
        _buttonNewGame.onClick.RemoveAllListeners();
        _buttonExit.onClick.RemoveAllListeners();
        _buttonFeedbackMenu.onClick.RemoveAllListeners();
        _buttonContinueGame.onClick.RemoveAllListeners();
    }

    private void TryNewGame()
    {
        if (!_fileSaveLoadStrategy.CheckLoadSaveFile())
        {
            NewGame();
        }
    }

    private void NewGame()
    {
        _controlSettings.ChangeLoadGame(true);
        _controlLogic.StartGame();
        //PlayerPrefs.DeleteAll();
    }

    private void ContinueGame()
    {
        _controlSettings.ChangeLoadGame(false);
        _controlLogic.StartGame();
        //PlayerPrefs.DeleteAll();
    }

    private void Exit()
    {
        _controlLogic.Exit();
    }

    private void FeedbackMenu()
    {
        _controlLogic.FeedbackMenu();
    }
}