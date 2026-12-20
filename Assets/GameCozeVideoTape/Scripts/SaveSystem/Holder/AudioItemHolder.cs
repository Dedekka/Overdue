using System;
using System.Collections.Generic;
using UnityEngine;

public class AudioItemHolder 
{
    [field: SerializeField] public SaveAudioItem SaveAudioItem { get; private set; }

    public List<int> IdUpAudioItem = new();

    public event Action OnUpdateItems;
    public event Action OnSave;
    
    public void AddAudioItem(List<int> idUpAudioItem)
    {
        if (SaveAudioItem == null)
        {
            SaveAudioItem = new SaveAudioItem(idUpAudioItem);
        }
        else
        {
            SaveAudioItem.SetSave(idUpAudioItem);
        }
    }

    public void UpdateItems()
    {
        IdUpAudioItem = SaveAudioItem.IdUpAudioItem;
        OnUpdateItems?.Invoke();
    }

    public void Save()
    {
        OnSave?.Invoke();
    }
}

