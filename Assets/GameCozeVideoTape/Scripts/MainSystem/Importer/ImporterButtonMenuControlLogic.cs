using System;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class ImporterButtonMenuControlLogic : IInitializable, IDisposable
{
    private Button _buttonContinueGame;
    private Button _buttonNewGame;
    private Button _buttonExit;
    private Button _buttonFeedbackMenu;
    private ControlLogic _controlLogic;
    private ControlSettings _controlSettings;
    
    public ImporterButtonMenuControlLogic(ControlLogic controlLogic, Button buttonNewGame, Button buttonExit, Button buttonFeedbackMenu, Button buttonContinueGame, ControlSettings controlSettings)
    {
        _controlSettings = controlSettings;
        _buttonContinueGame = buttonContinueGame;
        _controlLogic = controlLogic;
        _buttonNewGame = buttonNewGame;
        _buttonExit = buttonExit;
        _buttonFeedbackMenu = buttonFeedbackMenu;
    }

    public void Initialize()
    {
        _buttonNewGame.onClick.AddListener(() => NewGame());
        _buttonContinueGame.onClick.AddListener(() => ContinueGame());
        _buttonExit.onClick.AddListener(() => Exit());
        _buttonFeedbackMenu.onClick.AddListener(() => FeedbackMenu());
    }

    public void Dispose()
    {
        _buttonNewGame.onClick.RemoveAllListeners();
        _buttonExit.onClick.RemoveAllListeners();
        _buttonFeedbackMenu.onClick.RemoveAllListeners();
        _buttonContinueGame.onClick.RemoveAllListeners();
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