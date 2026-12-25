using System.Collections.Generic;
using UnityEngine;

public class CassetteRenderer
{
    private ViewRenderer _viewRenderer;
    private Material _material;
    private ListCover _listCover;

    public CassetteRenderer(ViewRenderer viewRenderer, Material material, ListCover listCover)
    {
        _viewRenderer = viewRenderer;
        _material = material;
        _listCover = listCover;
    }
    
    public void Initialization()
    {
        _listCover.Initialization();
    }

    public void SetCassette(List<CassetteObject> listCassette)
    {
        CassetteObject tempCassetteObject;
        for (int i = 0; i < listCassette.Count; i++)
        {
            tempCassetteObject = listCassette[i];

            _viewRenderer.Initialization(_material, tempCassetteObject.gameObject, tempCassetteObject.ItemSettings.MaterialIndex);

            GetTextureCover(tempCassetteObject);
        }
    }

    private void GetTextureCover(CassetteObject cassette)
    {
        Texture tempTexture = _listCover.GetIdAtlas(cassette.ItemSettings.Atlas);

        _viewRenderer.ChangeCover(cassette, tempTexture);
        //_viewRenderer.Initialization(_material, tempCassetteObject.gameObject, tempCassetteObject.ItemSettings.MaterialIndex);

    }
}