using SaveLoadSystem;
using System.Collections.Generic;
using UnityEngine;

public class CatSaveLoadData : SaveLoadData
{
    public CatSaveLoadData(string id, bool data) : base(id, new object[] { data })
    {

    }
}