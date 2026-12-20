using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class PresentSaveLoadData : SaveLoadData
{
    public PresentSaveLoadData(string id, Dictionary<int, bool> data) : base(id, new object[] { data })
    {

    }
}