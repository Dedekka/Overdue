using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class SaveCat : ISaveLoadObject
{
    public string ComponentSaveId => "SaveCat";
    public bool LoadedIsActive;

    public SaveCat(bool isActive)
    {
        LoadedIsActive = isActive;
    }

    public void SetSave(bool isActive)
    {
        LoadedIsActive = isActive;
    }

    public SaveLoadData GetSaveLoadData()
    {
        return new CatSaveLoadData(ComponentSaveId, LoadedIsActive);
    }
    
    public void RestoreValues(SaveLoadData loadData)
    {
        LoadedIsActive = false;
        if (loadData?.Data == null || loadData.Data.Length < 1)
        {
            Debug.LogError($"Can't restore values. Length :{loadData.Data.Length}");
            return;
        }
        LoadedIsActive = ((JArray)loadData.Data[0]).ToObject<bool>();
    }
}