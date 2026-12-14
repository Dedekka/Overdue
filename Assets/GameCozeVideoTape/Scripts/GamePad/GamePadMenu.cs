using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

public class GamePadMenu : IInitializable
{
    private List<ButtonIndex> _selectedPanel;
    private EventSystem _eventSystem;

    public GamePadMenu(List<ButtonIndex> selectedPanel)
    {
        _selectedPanel = selectedPanel;
    }

    public void Initialize()
    {
        _eventSystem = EventSystem.current;
        //Debug.Log($"Initialize, _eventSystem ={_eventSystem == null}");
        ActiveButton(0);
    }

    public void ActiveButton(int indexPanel)
    {
        if (CheckButton(indexPanel))
        {
            ChangeButton(indexPanel);
        }
        else
        {
            Debug.LogWarning($"Not Found ActiveButton, indexPanel:{indexPanel}");
        }
    }

    private bool CheckButton(int index)
    {
        bool isSuccess = true;

        if (_eventSystem == null) { isSuccess = false; }

        //if (index >= _selectedPanel.Count) { isSuccess = false; }
        if (!_selectedPanel.Exists((x) => x.IdPage == index)) { isSuccess = false; }

        //Debug.Log($"CheckButton, _eventSystem ={_eventSystem == null}, index >= _selectedPanel.Count {index >= _selectedPanel.Count}");
        return isSuccess;
    }

    private void ChangeButton(int index)
    {
        //GameObject SelectedGameObject = _selectedPanel[index];
        ButtonIndex SelectedGameObject = _selectedPanel.Find((x) => x.IdPage == index);
        if (SelectedGameObject == null) { return; }
        GameObject SelectedObject = SelectedGameObject.NextPage.gameObject;
        _eventSystem.SetSelectedGameObject(SelectedObject);
    }

    public void ChangeButton(GameObject SelectedGameObject)
    {
        if (SelectedGameObject == null) { return; }
        _eventSystem.SetSelectedGameObject(SelectedGameObject);
    }
}