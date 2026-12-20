using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class AudioItemSaveLoadData : SaveLoadData
{
    public AudioItemSaveLoadData(string id, List<int> data) : base(id, new object[] { data })
    {

    }
}

