using System;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using Zenject;

public class ChangerText : IInitializable, IDisposable
{
    private ControlTimeAutoSave _controlTimeAutoSave;
    private LocalizeStringEvent _autoSaveString;

    private const string _table = "Menu";
    private const string none = "#Menu.AutoSave.none";
    private const string minutes_15 = "#Menu.AutoSave.15M";
    private const string minutes_30 = "#Menu.AutoSave.30M";

    public ChangerText(ControlTimeAutoSave controlTimeAutoSave, Slider sliderTimeAutoSave, LocalizeStringEvent autoSaveString)
    {
        _controlTimeAutoSave = controlTimeAutoSave;
        _autoSaveString = autoSaveString;
    }

    public void Initialize()
    {
        _controlTimeAutoSave.OnChangeAutoSaveState += OnChangeAutoSaveState;
        _autoSaveString.SetTable(_table);
        ChangeString();
    }

    public void Dispose()
    {
        _controlTimeAutoSave.OnChangeAutoSaveState -= OnChangeAutoSaveState;
    }

    private void OnChangeAutoSaveState()
    {
        ChangeString();
    }

    private void ChangeString()
    {
        string entry = _controlTimeAutoSave.TimeWaitAutoSave switch
        {
            AutoSaveState.none => none,
            AutoSaveState.minutes_15 => minutes_15,
            AutoSaveState.minutes_30 => minutes_30,
            _ => minutes_15
        };
        _autoSaveString.SetEntry(entry);
    }

}
