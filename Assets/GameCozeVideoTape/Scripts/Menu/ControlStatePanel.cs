using UnityEngine;
using UnityEngine.Localization.Components;

public class ControlStatePanel : MonoBehaviour
{
    //[SerializeField] private List<StatePanel> _statePanels;
    [SerializeField] private LocalizeStringEvent _panel;

    private const string TablePause = "Game Pause";
    private const string Pause = "#Menu.Pause";
    private const string Tutorial = "#Menu.Tutorial";

    private const string TableMenu = "Menu";
    private const string Settings = "#Menu.Settings";

    private void Start()
    {
        _panel.SetTable(TablePause);
    }

    public void ChangeState(StatePanelUi state)
    {
        string entry = "";
        string Table = "";
        switch (state)
        {
            case StatePanelUi.Pause:
                Table = TablePause;
                entry = Pause;
                break;
            case StatePanelUi.Settings:
                Table = TableMenu;
                entry = Settings;
                break;
            case StatePanelUi.Tutorial:
                Table = TablePause;
                entry = Tutorial;
                break;
            default:
                break;
        }
        _panel.SetTable(Table);
        _panel.SetEntry(entry);
    }

}

public enum StatePanelUi
{
    Pause,
    Settings,
    Tutorial
}

//[Serializable]
//public class StatePanel
//{
//    public GameObject Panel;
//    public StatePanelUi StatePanelUi;
//}