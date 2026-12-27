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
            //if (tempCassetteObject.ItemSettings == null) { continue; }
            //int MaterialIndex = Random.Range(0, 300);
            _viewRenderer.Initialization(_material, tempCassetteObject.gameObject, tempCassetteObject.ItemSettings.MaterialIndex);
            //_viewRenderer.Initialization(_material, tempCassetteObject.gameObject, MaterialIndex);

            GetTextureCover(tempCassetteObject);
        }
    }

    private void GetTextureCover(CassetteObject cassette)
    {
        //Texture tempTexture = _listCover.GetIdAtlas(TypeCoverAtlas.Cover_4);
        Texture tempTexture = _listCover.GetIdAtlas(cassette.ItemSettings.Atlas);

        _viewRenderer.ChangeCover(cassette, tempTexture);

    }
}