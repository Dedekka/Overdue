using System;
using System.Collections.Generic;
using UnityEngine;

public class ListCover : IDisposable
{
    private DataAtlasCover _dataAtlasCover;
    private Texture _defaultTexture;
    private List<DataListCover> _dataLists;
    public ListCover(DataAtlasCover dataAtlasCover, Texture defaultTexture)
    {
        // Нужно добавить DataAtlasCover в Zenject
        _defaultTexture = defaultTexture;
        _dataAtlasCover = dataAtlasCover;
    }

    public void Initialization()
    {
        FindCover();
    }

    public void Dispose()
    {
        _dataLists?.Clear();
    }

    public Texture GetIdAtlas(TypeCoverAtlas typeCoverAtlas)
    {
        DataListCover dataListCover = _dataLists.Find((x) => x.IdListCover == typeCoverAtlas);

        Texture tempTexture = dataListCover == null ? _defaultTexture : dataListCover.TextureCover;

        return tempTexture;
    }

    private void FindCover()
    {
        _dataLists = new List<DataListCover>();
        List<CoverAtlasSettings> coverAtlasSettings = _dataAtlasCover.GetListAtlas();
        CoverAtlasSettings coverAtlas;
        for (int i = 0; i < coverAtlasSettings.Count; i++)
        {
            coverAtlas = coverAtlasSettings[i];
            DataListCover dataListCover = new DataListCover();
            dataListCover.IdListCover = coverAtlas.TypeAtlas;
            dataListCover.TextureCover = Resources.Load<Texture>(coverAtlas.Path);

            if (dataListCover.TextureCover == null)
            {
                dataListCover.TextureCover = _defaultTexture;
            }
            _dataLists.Add(dataListCover);
        }
    }
}

public class DataListCover
{
    public TypeCoverAtlas IdListCover;
    public Texture TextureCover;
}

//private UiButtonText FindType(string text, DeviceType deviceType)
//{
//    return new UiButtonText()
//    {
//        DeviceType = deviceType,
//        Text = text
//    };
//}
//}