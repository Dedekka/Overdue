using Newtonsoft.Json.Linq;
using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class SaveFullScreenTutorialEvent : ISaveLoadObject
{
    public string ComponentSaveId => "SaveFullScreenTutorialEvent";
    public List<int> ComplitedTutorialEvent = new List<int>();

    public SaveFullScreenTutorialEvent(List<int> idPlayerSay)
    {
        ComplitedTutorialEvent = idPlayerSay;
    }

    public void SetSave(List<int> idPlayerSay)
    {
        ComplitedTutorialEvent = idPlayerSay;
    }

    public SaveLoadData GetSaveLoadData()
    {
        return new FullScreenTutorialEventSaveLoadData(ComponentSaveId, ComplitedTutorialEvent);
    }

    public void RestoreValues(SaveLoadData loadData)
    {
        ComplitedTutorialEvent = new List<int>();
        if (loadData?.Data == null || loadData.Data.Length < 1)
        {
            Debug.LogError($"Can't restore values. Length :{loadData.Data.Length}");
            return;
        }
        var items = ((JArray)loadData.Data[0]).ToObject<List<int>>();
        ComplitedTutorialEvent.AddRange(items);
    }
}