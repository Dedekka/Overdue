using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class FullScreenTutorialEventSaveLoadData : SaveLoadData
{
    public FullScreenTutorialEventSaveLoadData(string id, List<int> data) : base(id, new object[] { data })
    {

    }
}
