using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DataCassets", menuName = "Create/DataCassets")]
public class DataCassets : ScriptableObject, IDatable
{
    [SerializeField] private List<ItemSettings> itemSettings;
    private Dictionary<int, ItemSettings> _cassetsData;

    private bool _checkDictionary => _cassetsData == null;

    public void Initialization(MainGoogleSettings mainGoogleSettings)
    {
        itemSettings = mainGoogleSettings.Items;
    }

    public List<int> GetMaterialIndex()
    {
        List<int> materialIndex = new List<int>();

        for (int i = 0; i < itemSettings.Count; i++)
        {
            materialIndex.Add(itemSettings[i].MaterialIndex);
        }

        return materialIndex;
    }

    public void GetSettings(List<CassetteObject> cassettes)
    {
        CassetteObject tempCassette;
        for (int i = 0; i < cassettes.Count; i++)
        {
            tempCassette = cassettes[i];

            ItemSettings tempSettings = GetItem(tempCassette.Id);
            //if (tempSettings == null) { continue; }

            tempCassette.SetSettings(tempSettings);
        }
    }

    public int GetMaxCassette()
    {
        return itemSettings.Count;
    }

    public ItemSettings GetItem(int id)
    {
        if (_checkDictionary)
        {
            SetDictionary(itemSettings);
        }
        ItemSettings tempItem = _cassetsData.TryGetValue(id, out ItemSettings item) ? item : null;
        return tempItem;
    }

    private void SetDictionary(List<ItemSettings> itemSettings)
    {
        _cassetsData = new Dictionary<int, ItemSettings>();
        foreach (var item in itemSettings)
        {
            _cassetsData.Add(item.Id, item);
        }
    }

}