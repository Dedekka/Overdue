using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class GoalControllerSaveLoadData : SaveLoadData
{
    public GoalControllerSaveLoadData(string id, List<GoalEvent> data) : base(id, new object[] { data })
    {

    }
}
