using Newtonsoft.Json.Linq;
using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class SaveAudioItem : ISaveLoadObject
{
    public string ComponentSaveId => "SaveAudioItem";
    public List<int> IdUpAudioItem = new();

    public SaveAudioItem(List<int> idUpAudioItem)
    {
        IdUpAudioItem = idUpAudioItem;
    }

    public void SetSave(List<int> idUpAudioItem)
    {
        IdUpAudioItem = idUpAudioItem;
    }


    public SaveLoadData GetSaveLoadData()
    {
        return new AudioItemSaveLoadData(ComponentSaveId, IdUpAudioItem);
    }

    public void RestoreValues(SaveLoadData loadData)
    {
        IdUpAudioItem.Clear();
        if (loadData?.Data == null || loadData.Data.Length < 1)
        {
            Debug.LogError($"Can't restore values. Length :{loadData.Data.Length}");
            return;
        }
        var items = ((JArray)loadData.Data[0]).ToObject<List<int>>();
        IdUpAudioItem.AddRange(items);
        //Debug.Log($"RestoreValues, IdUpAudioItem.Count :{IdUpAudioItem.Count}");
    }
}