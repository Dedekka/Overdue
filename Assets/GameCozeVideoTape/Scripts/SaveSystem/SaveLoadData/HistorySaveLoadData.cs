using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class HistorySaveLoadData : SaveLoadData
{
    public HistorySaveLoadData(string id, int IdCurrentEventHistory,int LoadedComplitedEvents) : base(id, new object[] { IdCurrentEventHistory , LoadedComplitedEvents })
    {

    }
}
