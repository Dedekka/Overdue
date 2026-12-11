using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSaySaveLoadData : SaveLoadData
{
    public PlayerSaySaveLoadData(string id, List<int> data) : base(id, new object[] { data })
    {

    }
}
