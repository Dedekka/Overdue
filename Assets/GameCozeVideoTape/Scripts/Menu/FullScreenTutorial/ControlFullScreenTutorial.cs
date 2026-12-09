using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ControlFullScreenTutorial : IInitializable, IDisposable
{
    public bool IsActive => _isActive;
    private DataFullScreenTutorialKey _dataFullScreenTutorialKey;
    private FullScreenTutorialUi _fullScreenTutorialUi;
    private FullScreenTutorialHolder _fullScreenTutorialHolder;

    public List<int> LoadedIdEventHistory;
    private bool _isActive;

    public event Action<bool> OnStateFullScreenTutorial;

    public ControlFullScreenTutorial(FullScreenTutorialUi fullScreenTutorialUi, DataFullScreenTutorialKey dataFullScreenTutorialKey, FullScreenTutorialHolder fullScreenTutorialHolder)
    {
        _fullScreenTutorialUi = fullScreenTutorialUi;
        _dataFullScreenTutorialKey = dataFullScreenTutorialKey;
        _fullScreenTutorialHolder = fullScreenTutorialHolder;
        LoadedIdEventHistory = new List<int>();
    }

    public void Initialize()
    {
        _fullScreenTutorialHolder.AddFullScreenTutorialEvent(LoadedIdEventHistory);
        _fullScreenTutorialHolder.OnSave += OnSave;
        _fullScreenTutorialHolder.OnUpdateItems += OnUpdateItems;
    }


    public void Dispose()
    {
        _fullScreenTutorialHolder.OnSave -= OnSave;
        _fullScreenTutorialHolder.OnUpdateItems -= OnUpdateItems;
    }

    public void ControlActive(bool isActive)
    {
        _isActive = isActive;
        _fullScreenTutorialUi.ControlActive(isActive);
        OnStateFullScreenTutorial?.Invoke(isActive);
    }

    public void SetPanel(int id)
    {
        if (UseFullScreenTutorial(id))
        {
            FindSettings(id);
        }
    }

    private void OnUpdateItems()
    {
        LoadedIdEventHistory = _fullScreenTutorialHolder.LoadedIdEventHistory;
    }

    private void OnSave()
    {
        _fullScreenTutorialHolder.AddFullScreenTutorialEvent(LoadedIdEventHistory);
    }

    private bool UseFullScreenTutorial(int idSayEvent)
    {
        bool isFirstUse = false;
        if (LoadedIdEventHistory.Exists((x) => x == idSayEvent))
        {
            foreach (var item in LoadedIdEventHistory)
            {
                Debug.Log($"Event:{item}");
            }
            //Debug.LogError($"Double add idSayEvent:{idSayEvent}");
        }
        else
        {
            isFirstUse = true;
            LoadedIdEventHistory.Add(idSayEvent);
        }
        return isFirstUse;
    }

    private void FindSettings(int id)
    {
        FullScreenTutorialKeySettings fullScreenTutorialKeySettings = _dataFullScreenTutorialKey.GetTutorialSettings(id);
        _fullScreenTutorialUi.SetPanel(fullScreenTutorialKeySettings.KeyHeader, fullScreenTutorialKeySettings.KeyBody, fullScreenTutorialKeySettings.Video);
        ControlActive(true);
    }
}