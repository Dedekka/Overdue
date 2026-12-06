using Newtonsoft.Json.Linq;
using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class SaveGoalController : ISaveLoadObject
{
    public string ComponentSaveId => "SaveGoalController";
    public List<GoalEvent> ComplitedGoal = new List<GoalEvent>();

    public SaveGoalController(List<GoalEvent> idPlayerSay)
    {
        ComplitedGoal = idPlayerSay;
    }

    public void SetSave(List<GoalEvent> idPlayerSay)
    {
        ComplitedGoal = idPlayerSay;
    }

    public SaveLoadData GetSaveLoadData()
    {
       return new GoalControllerSaveLoadData(ComponentSaveId, ComplitedGoal);
    }

    public void RestoreValues(SaveLoadData loadData)
    {
        ComplitedGoal = new List<GoalEvent>();
        if (loadData?.Data == null || loadData.Data.Length < 1)
        {
            Debug.LogError($"Can't restore values. Length :{loadData.Data.Length}");
            return;
        }
        var items = ((JArray)loadData.Data[0]).ToObject<List<GoalEvent>>();
        ComplitedGoal.AddRange(items);
    }
}

public class GoalEvent
{
    public int Id;
    public bool IsComplited;
}