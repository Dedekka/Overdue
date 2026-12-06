using Newtonsoft.Json.Linq;
using SaveLoadSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

public class SavePlayerSay : ISaveLoadObject
{
    public string ComponentSaveId => "SavePlayerSay";
    public List<int> IdPlayerSay = new List<int>();

    public SavePlayerSay(List<int> idPlayerSay)
    {
        IdPlayerSay = idPlayerSay;
    }

    public void SetSave(List<int> idPlayerSay)
    {
        IdPlayerSay = idPlayerSay;
    }

    public SaveLoadData GetSaveLoadData()
    {
        return new PlayerSaySaveLoadData(ComponentSaveId, IdPlayerSay);
    }

    public void RestoreValues(SaveLoadData loadData)
    {
        IdPlayerSay = new List<int>();
        if (loadData?.Data == null || loadData.Data.Length < 1)
        {
            Debug.LogError($"Can't restore values. Length :{loadData.Data.Length}");
            return;
        }
        var items = ((JArray)loadData.Data[0]).ToObject<List<int>>();
        IdPlayerSay.AddRange(items);
    }
}