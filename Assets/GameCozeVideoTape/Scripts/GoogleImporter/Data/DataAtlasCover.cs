using System.Collections.Generic;
using UnityEngine;

public class DataAtlasCover : ScriptableObject, IDatable
{
    [SerializeField] private List<CoverAtlasSettings> itemSettings;
    private Dictionary<int, CoverAtlasSettings> _cassetsData;

    private bool _checkDictionary => _cassetsData == null;

    public void Initialization(MainGoogleSettings mainGoogleSettings)
    {
        itemSettings = mainGoogleSettings.AtlasSettings;
    }

    public List<CoverAtlasSettings> GetListAtlas()
    {
        return itemSettings;
    }

    public CoverAtlasSettings GetCoverAtlas(int id)
    {
        if (_checkDictionary)
        {
            SetDictionary(itemSettings);
        }
        CoverAtlasSettings tempItem = _cassetsData.TryGetValue(id, out CoverAtlasSettings item) ? item : null;
        return tempItem;
    }

    private void SetDictionary(List<CoverAtlasSettings> itemSettings)
    {
        _cassetsData = new Dictionary<int, CoverAtlasSettings>();
        foreach (var item in itemSettings)
        {
            _cassetsData.Add(item.ID, item);
        }
    }
}