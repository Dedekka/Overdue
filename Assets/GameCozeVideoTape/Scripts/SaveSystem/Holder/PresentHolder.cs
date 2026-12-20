using System;
using System.Collections.Generic;
using UnityEngine;

public class PresentHolder
{
    [field: SerializeField] public SavePresent SavePresent { get; private set; }

    public Dictionary<int, bool> LoadPresents = new();

    public event Action OnUpdateItems;
    public event Action OnSave;

    public void AddPresentEvent(Dictionary<int, bool> loadPresents)
    {
        if (SavePresent == null)
        {
            SavePresent = new SavePresent(loadPresents);
            SavePresent.SetSave(loadPresents);
        }
        else
        {
            SavePresent.SetSave(loadPresents);
        }
    }

    public void UpdateItems()
    {
        LoadPresents = SavePresent.LoadPresents;
        OnUpdateItems?.Invoke();
    }

    public void Save()
    {
        OnSave?.Invoke();
    }
}

public class LoadPresent
{
    public int Id;
    public bool IsInstall;
}
