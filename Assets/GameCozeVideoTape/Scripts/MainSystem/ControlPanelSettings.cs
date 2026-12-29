using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ControlPanelSettings : IDisposable, IInitializable, ISelected
{
    public int CountPage => _pageButtons.Count;
    private List<PageButton> _pageButtons;
    private GameObject _selectedPanel;
    private GamePadMenu _gamePadMenu;
    private PageButton _settigsPanel;
    private List<GameObject> _closeObject;

    public ControlPanelSettings(SettingsButton pageButtons, PageButton settigsPanel, GamePadMenu gamePadMenu, List<GameObject> closeObject)
    {
        _pageButtons = pageButtons.PageButtons;
        _gamePadMenu = gamePadMenu;
        _settigsPanel = settigsPanel;
        _closeObject = closeObject;
    }

    public void Dispose()
    {
        _pageButtons[0].NextPage.onClick.RemoveAllListeners();
        _pageButtons[1].NextPage.onClick.RemoveAllListeners();
        _pageButtons[2].NextPage.onClick.RemoveAllListeners();
        _pageButtons[3].NextPage.onClick.RemoveAllListeners();
        _settigsPanel.NextPage.onClick.RemoveAllListeners();
    }

    public void Initialize()
    {
        _pageButtons[0].NextPage.onClick.AddListener(() => ActivePanel(0));
        _pageButtons[1].NextPage.onClick.AddListener(() => ActivePanel(1));
        _pageButtons[2].NextPage.onClick.AddListener(() => ActivePanel(2));
        _pageButtons[3].NextPage.onClick.AddListener(() => ActiveInputPanel(3, false));
        //_pageButtons[3].NextPage.onClick.AddListener(() => ActivePanel(3));
        //_settigsPanel.NextPage.onClick.AddListener(() => ActivePanel(2));
        _settigsPanel.NextPage.onClick.AddListener(() => ActiveInputPanel(2, true));
    }

    public void ActivePanel(int idPanel)
    {
        //Debug.Log($"ActivePanel, idPanel:{idPanel}");
        if (CheckActivePanel(idPanel)) { return; }
        for (int i = 0; i < _pageButtons.Count; i++)
        {
            _pageButtons[i].LastPage.SetActive(false);
        }
        PageButton pageButton = _pageButtons.Find((x) => x.IdPage == idPanel);
        pageButton.LastPage.SetActive(true);
        _selectedPanel = pageButton.NextPage.gameObject;
    }

    private void ActiveInputPanel(int idPanel, bool isActive)
    {
        for (int i = 0; i < _closeObject.Count; i++)
        {
            _closeObject[i].gameObject.SetActive(isActive);
        }

        if (isActive)
        {
            _gamePadMenu.ActiveButton(1);
        }
        else
        {
            _gamePadMenu.ActiveButton(4);
        }

        _settigsPanel.LastPage.SetActive(isActive);
        ActivePanel(idPanel);
    }

    private bool CheckActivePanel(int idPanel)
    {
        bool isUnSuccess = false;

        if (idPanel >= _pageButtons.Count) { isUnSuccess = true; }
        else if (_pageButtons[idPanel].LastPage.activeSelf) { isUnSuccess = true; }

        return isUnSuccess;
    }

    public GameObject SelectedPanel()
    {
        return _selectedPanel;
    }
}

public interface ISelected
{
    public int CountPage { get; }
    public void ActivePanel(int idPanel);
    public GameObject SelectedPanel();
}