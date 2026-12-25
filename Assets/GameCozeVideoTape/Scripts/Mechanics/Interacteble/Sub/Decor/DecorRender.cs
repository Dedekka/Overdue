using System;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public class DecorRender
{
    public GameObject Item;
   
    //[SerializeField] private List<Renderer> _renderer;
    private List<DataItemRender> _dataItemRender;
    private Material _slotMaterial;
    private SelectedItemEffect _selectedItemEffect;


    public void Initialization(SelectedItemEffect selectedItemEffect)
    {
        _selectedItemEffect = selectedItemEffect;
        _dataItemRender = new List<DataItemRender>();
    }

    public void SetMaterial(Material slotMaterial)
    {
        _slotMaterial = slotMaterial;
        Renderer[] renderers = Item.GetComponentsInChildren<Renderer>();
      
        for (int i = 0; i < renderers.Length; i++)
        {
            DataItemRender dataItemRender = new DataItemRender();
            dataItemRender.Renderer = renderers[i];
            dataItemRender.Materials = dataItemRender.Renderer.materials;
            _dataItemRender.Add(dataItemRender);
        }
    }

    public void VisibleSlot(bool visible)
    {
        Item.SetActive(visible);
        Debug.Log($"DataItemRender-? {_dataItemRender == null}, Item:{Item.name}");

        for (int i = 0; i < _dataItemRender.Count; i++)
        {
            _selectedItemEffect.ControlActionOutline(_dataItemRender[i].Renderer);
        }
    }

    public void ActiveDecor()
    {
        Item.SetActive(true);
        for (int i = 0; i < _dataItemRender.Count; i++)
        {
            _selectedItemEffect.ClearEffects(_dataItemRender[i].Renderer);
            _dataItemRender[i].Renderer.materials = _dataItemRender[i].Materials;
        }
    }
}

[Serializable]
public class DataItemRender
{
    public Renderer Renderer;
    public Material[] Materials;

}