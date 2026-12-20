using Newtonsoft.Json.Linq;
using SaveLoadSystem;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class SaveRack : ISaveLoadObject
{
    public string ComponentSaveId => "SaveRack";

    public List<RackData> Items { get; private set; } = new();
    public int IdTvSlot;

    public SaveRack(int idTvSlot, params RackData[] rackData )
    {
        Items.AddRange(rackData);
        IdTvSlot = idTvSlot;
    }

    public void SetSave(int idTvSlot, params RackData[] rackData)
    {
        Items.Clear();
        Items.AddRange(rackData);
        IdTvSlot = idTvSlot;
    }

    public SaveLoadData GetSaveLoadData()
    {
        return new RackSaveLoadData(ComponentSaveId, Items, IdTvSlot);
    }

    public void RestoreValues(SaveLoadData loadData)
    {
        Items.Clear();

        if (loadData?.Data == null || loadData.Data.Length < 2)
        {
            Debug.LogError($"Can't restore values. Length :{loadData.Data.Length}");
            return;
        }

        // [0] - (JArray) with items
        // [1] - (int) equippedItem
        // [2] - (int) equippedArmor

        var items = ((JArray)loadData.Data[0]).ToObject<List<RackData>>();
        Items.AddRange(items);
        IdTvSlot = Convert.ToInt32(loadData.Data[1]);
    }
}

[Serializable]
public class RackData
{
    [field: SerializeField] public int IdGange { get; set; }
    [field: SerializeField] public SaveSubGange[] SubGangeData { get; set; }
}

[Serializable]
public struct SaveSubGange
{
    public int IdSubGange; 
    public SaveSlot[] Slots; 
}

[Serializable]
public struct SaveSlot
{
    //public int IdSubGange;
    public int IdSlot;
    public int IdCassette;
}