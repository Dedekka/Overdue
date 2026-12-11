using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using static Unity.VisualScripting.Icons;

public class ControlTimeAutoSave : IInitializable, IDisposable
{
    public AutoSaveState TimeWaitAutoSave => _controlSettings.StateTimeWaitAutoSave;
    private ControlSettings _controlSettings;
    private Slider _sliderTimeAutoSave;
    public event Action OnChangeAutoSaveState;

    public ControlTimeAutoSave(ControlSettings controlSettings, Slider sliderTimeAutoSave)
    {
        _controlSettings = controlSettings;
        _sliderTimeAutoSave = sliderTimeAutoSave;
    }

    public void Initialize()
    {
        _sliderTimeAutoSave.value = GetValue(TimeWaitAutoSave);
        _sliderTimeAutoSave.onValueChanged.AddListener(ChangeTimeWait);
        ChangeTimeWait(_sliderTimeAutoSave.value);
    }

    public void Dispose()
    {
        _sliderTimeAutoSave.onValueChanged.RemoveListener(ChangeTimeWait);
    }

    public void ChangeTimeWaitAutoSave(int timeWait)
    {
        AutoSaveState autoSaveState = AutoSaveState.none;

        if (timeWait < 0)
        {
            autoSaveState = AutoSaveState.none;
        }
        else if (timeWait == 0)
        {
            autoSaveState = AutoSaveState.minutes_15;
        }
        else if (timeWait > 0)
        {
            autoSaveState = AutoSaveState.minutes_30;
        }

        _controlSettings.ChangeStateAutoSave(autoSaveState);
        OnChangeAutoSaveState?.Invoke();
    }

    private void ChangeTimeWait(float value)
    {
        ChangeTimeWaitAutoSave((int)value);
    }

    private int GetValue(AutoSaveState autoSaveState)
    {
        int value = autoSaveState switch
        {
            AutoSaveState.none => -1,
            AutoSaveState.minutes_15 => 0,
            AutoSaveState.minutes_30 => 1,
            _ => 0
        };
        
        return value;
    }
}

