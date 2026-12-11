using System.Collections.Generic;
using UnityEngine;
using System;

public class CatHolder 
{
    [field: SerializeField] public SaveCat SaveCat { get; private set; }

    public bool LoadedIsActive;
    
    public event Action OnUpdateItems;
    public event Action OnSave;

    public void AddStateCat(bool isActive)
    {
        if (SaveCat == null)
        {
            SaveCat = new SaveCat(isActive);
        }
        else
        {
            SaveCat.SetSave(isActive);
        }
    }

    public void UpdateItems()
    {
        LoadedIsActive = SaveCat.LoadedIsActive;
        OnUpdateItems?.Invoke();
    }

    public void Save()
    {
        OnSave?.Invoke();
    }
}