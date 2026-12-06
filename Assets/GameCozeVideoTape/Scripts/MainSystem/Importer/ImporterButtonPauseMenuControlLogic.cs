using Cysharp.Threading.Tasks;
using SaveLoadSystem;
using System;
using UnityEngine.UI;
using Zenject;


public class ImporterButtonPauseMenuControlLogic : IInitializable, IDisposable
{
    private Button _buttonBackMenu;
    private Button _buttonExit;
    private ControlLogic _controlLogic;
    private Saver _saver;

    public ImporterButtonPauseMenuControlLogic(ControlLogic controlLogic, Button buttonBackMenu, Button buttonExit, Saver saver)
    {
        _saver = saver;
        _controlLogic = controlLogic;
        _buttonBackMenu = buttonBackMenu;
        _buttonExit = buttonExit;
    }

    public void Dispose()
    {
        _buttonBackMenu.onClick.RemoveAllListeners();
        _buttonExit.onClick.RemoveAllListeners();
    }

    public void Initialize()
    {
        //_buttonBackMenu.onClick.AddListener(() => BackMenu());
        //_buttonExit.onClick.AddListener(() => Exit());
        _buttonBackMenu.onClick.AddListener(() => WaitSave(BackMenu).Forget());
        _buttonExit.onClick.AddListener(() => WaitSave(Exit).Forget());
    }

    private void BackMenu()
    {
        // Сохранить прогресс
        _controlLogic.BackMenu();
    }

    private void Exit()
    {
        // Сохранить прогресс
        _controlLogic.Exit();
    }

    private async UniTask WaitSave(Action action)
    {
        await UniTask.Yield();
        //await _saver.Save();
        action?.Invoke();
    }
}