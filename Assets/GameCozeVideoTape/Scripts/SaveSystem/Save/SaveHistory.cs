using SaveLoadSystem;
using System;
using UnityEngine;

public class SaveHistory : ISaveLoadObject
{
    public string ComponentSaveId => "SaveHistoryAndComplited";
    public int IdCurrentEventHistory = -1;
    public int LoadedComplitedEvents = -1;

    public SaveHistory(int idCurrentEvent, int loadedComplitedEvents)
    {
        IdCurrentEventHistory = idCurrentEvent;
        LoadedComplitedEvents = loadedComplitedEvents;
    }

    public void SetSave(int idCurrentEvent , int loadedComplitedEvents )
    {
        SetSaveCurrentEventHistory(idCurrentEvent);
        SetSaveComplitedEvents(loadedComplitedEvents);
    }

    public void SetSaveComplitedEvents( int loadedComplitedEvents )
    {
        LoadedComplitedEvents = loadedComplitedEvents;
    }

    public void SetSaveCurrentEventHistory(int idCurrentEvent )
    {
        IdCurrentEventHistory = idCurrentEvent;
    }

    public SaveLoadData GetSaveLoadData()
    {
        return new HistorySaveLoadData(ComponentSaveId, IdCurrentEventHistory, LoadedComplitedEvents);
    }

    public void RestoreValues(SaveLoadData loadData)
    {
        IdCurrentEventHistory = -1;
        LoadedComplitedEvents = -1;
        if (loadData?.Data == null || loadData.Data.Length < 2)
        {
            Debug.LogError($"Can't restore values. Length :{loadData.Data.Length}");
            return;
        }
        int items = Convert.ToInt32(loadData.Data[0]);
        IdCurrentEventHistory = items;
         items = Convert.ToInt32(loadData.Data[1]);
        LoadedComplitedEvents = items;
    }
}
