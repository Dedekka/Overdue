using System.Collections.Generic;
using UnityEngine;
using System;

public class GoalControllerHolder 
{
    [field: SerializeField] public SaveGoalController SaveGoalController { get; private set; }

    public List<GoalEvent> LoadedIdGoal;

    public event Action OnUpdateItems;
    public event Action OnSave;

    public void AddGoalEvent(List<GoalEvent> idCurrentEvent)
    {
        if (SaveGoalController == null)
        {
            SaveGoalController = new SaveGoalController(idCurrentEvent);
        }
        else
        {
            SaveGoalController.SetSave(idCurrentEvent);
        }
    }

    public void UpdateItems()
    {
        LoadedIdGoal = SaveGoalController.ComplitedGoal;
        OnUpdateItems?.Invoke();
    }

    public void Save()
    {
        OnSave?.Invoke();
    }
}

