using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using SaveLoadSystem;
using System;
using System.Threading;
using System.Threading.Tasks;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;
using Zenject;

public class AutoSave : IInitializable, ITickable, IDisposable
{
    private ControlTimeAutoSave _controlTimeAutoSave;
    private Saver _saver;
    private float _tempTime;
    private bool _isActive;

    public AutoSave(ControlTimeAutoSave controlTimeAutoSave,Saver saver)
    {
        _controlTimeAutoSave = controlTimeAutoSave;
        _saver = saver;
    }

    public void Initialize()
    {
        _controlTimeAutoSave.OnChangeAutoSaveState += OnChangeAutoSaveState;
        UpdateTime();
        _isActive = true;
    }

    public void Dispose()
    {
        _controlTimeAutoSave.OnChangeAutoSaveState -= OnChangeAutoSaveState;
    }

    private void OnChangeAutoSaveState()
    {
        UpdateTime();
    }

    public void Tick()
    {
        if (!_isActive) { return; }
        if (_tempTime < Time.time)
        {
            _isActive = false;
            ProgressSave().Forget();
        }
    }

    private async UniTaskVoid ProgressSave()
    {
        Debug.Log($"AutoSave: {Time.time}");
       await _saver.Save();
        UpdateTime();
    }

    private float GetMinutes()
    {
        float timeWaitAutoSave = (int)_controlTimeAutoSave.TimeWaitAutoSave;
        _isActive = timeWaitAutoSave > 0;
        float minutes = timeWaitAutoSave;// * 60f;
        return minutes;
    }

    private void UpdateTime()
    {
        _tempTime = Time.time + GetMinutes();
    }
}

public enum AutoSaveState
{
    none = -1,
    minutes_15 = 15,
    minutes_30 = 30,
}