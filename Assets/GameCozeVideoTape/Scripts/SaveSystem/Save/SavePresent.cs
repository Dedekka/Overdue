using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class SavePresent : ISaveLoadObject
{
    public string ComponentSaveId => "SavePresent";
    public Dictionary<int, bool> LoadPresents = new();

    public SavePresent(Dictionary<int, bool> loadPresents)
    {
        LoadPresents = loadPresents;
    }

    public void SetSave(Dictionary<int, bool> loadPresents)
    {
        LoadPresents = loadPresents;
    }

    public SaveLoadData GetSaveLoadData()
    {
        return new PresentSaveLoadData(ComponentSaveId, LoadPresents);
    }

    public void RestoreValues(SaveLoadData loadData)
    {
        LoadPresents.Clear();
        if (loadData?.Data == null || loadData.Data.Length < 1)
        {
            Debug.LogError($"Can't restore values. Length :{loadData.Data.Length}");
            return;
        }

        LoadPresents = JsonConvert.DeserializeObject<Dictionary<int, bool>>(loadData.Data[0].ToString());
    }
}