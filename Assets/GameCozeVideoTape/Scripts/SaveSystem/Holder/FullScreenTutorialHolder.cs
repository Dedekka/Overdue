using SaveLoadSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

public class FullScreenTutorialHolder 
{
    [field: SerializeField] public SaveFullScreenTutorialEvent SaveFullScreenTutorialEvent { get; private set; }

    public List<int> LoadedIdEventHistory;

    public event Action OnUpdateItems;
    public event Action OnSave;

    public void AddFullScreenTutorialEvent(List<int> idCurrentEvent)
    {
        if (SaveFullScreenTutorialEvent == null)
        {
            SaveFullScreenTutorialEvent = new SaveFullScreenTutorialEvent(idCurrentEvent);
        }
        else
        {
            SaveFullScreenTutorialEvent.SetSave(idCurrentEvent);
        }
    }

    public void UpdateItems()
    {
        LoadedIdEventHistory = SaveFullScreenTutorialEvent.ComplitedTutorialEvent;
        OnUpdateItems?.Invoke();
    }

    public void Save()
    {
        OnSave?.Invoke();
    }
}
