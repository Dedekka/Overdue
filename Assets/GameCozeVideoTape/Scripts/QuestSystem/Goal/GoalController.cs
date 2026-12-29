using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GoalController : IInitializable, IDisposable
{
    public ListenerContext GoalContext { private set; get; }
    private List<Goal> _goals;
    private List<GoalEvent> _loadedIdGoal;
    private GoalFactory _goalFactory;
    private QuestViewUi _questViewUi;
    private ControlGoalLanguage _controlGoalLanguage;
    private ControlComplited _controlComplited;
    private ControlGoalTextIcon _ñontrolGoalTextIcon;
    private GoalControllerHolder _goalControllerHolder;

    public GoalController(ListenerContext goalContext, GoalFactory goalFactory, QuestViewUi questViewUi, ControlGoalLanguage controlGoalLanguage, ControlComplited controlComplited, ControlGoalTextIcon ñontrolGoalTextIcon, GoalControllerHolder goalControllerHolder)
    {
        GoalContext = goalContext;
        _goalControllerHolder = goalControllerHolder;
        _goals = new();
        _loadedIdGoal = new();
        _goalFactory = goalFactory;
        _questViewUi = questViewUi;
        _controlGoalLanguage = controlGoalLanguage;
        _controlComplited = controlComplited;
        _ñontrolGoalTextIcon = ñontrolGoalTextIcon;
    }

    public void Initialize()
    {
        Initialization();
    }

    public void Dispose()
    {
        _controlComplited.Dispose();
        _goalControllerHolder.OnSave -= OnSave;
        _goalControllerHolder.OnUpdateItems -= OnUpdateItems;
    }

    public void ChangeLanguage()
    {
        List<PanelQuestUi> tempPanelQuestUi = _questViewUi.GetPanelQuestUi();
        int tempIdQuest;
        for (int i = 0; i < tempPanelQuestUi.Count; i++)
        {
            tempIdQuest = tempPanelQuestUi[i].IdQuest;
            if (tempIdQuest <= 0) { continue; }
            ResetInitializationGoal(tempPanelQuestUi[i]);
            //SetInitializationGoal(tempIdQuest);
        }
    }

    public void OnChangeDevice()
    {
        List<PanelQuestUi> tempPanelQuestUi = _questViewUi.GetPanelQuestUi();
        int IdQuest;
        for (int i = 0; i < tempPanelQuestUi.Count; i++)
        {
            if (!tempPanelQuestUi[i].Select) { continue; }

            IdQuest = tempPanelQuestUi[i].IdQuest;

            if (IdQuest <= 0) { continue; }
            //SetInitializationGoal(IdQuest);
            ResetInitializationGoal(tempPanelQuestUi[i]);
        }
    }

    public void ActiveGoal(TutorialEventType type)
    {
        int idGoal = (int)type;

        if (UseGoal(idGoal) && !CheckActiveGoal(idGoal))
        {
            Goal currentGoal = _goals.Find((x) => x.Settings.TutorialEventType == type);
            currentGoal.Initialization(this);
            SetInitializationGoal(currentGoal.Settings.Id);
        }
    }

    public void ClearGoal(TutorialEventType type)
    {
        _questViewUi.ClearPanel(((int)type));
        Goal currentGoal = _goals.Find((x) => x.Settings.TutorialEventType == type);
        currentGoal.Stop();
        ComplitedGoal((int)type);
    }

    //public void ChangeComplitedEvents()
    //{
    //    _controlComplited.ChangeComplitedEvents();
    //}

    private void ComplitedGoal(int idGoalEvent)
    {
        GoalEvent goalEvent = _loadedIdGoal.Find((x) => x.Id == idGoalEvent);
        if (goalEvent == null) { return; }
        goalEvent.IsComplited = true;
    }

    private bool UseGoal(int idGoalEvent)
    {
        bool isFirstUse = false;
        if (_loadedIdGoal.Exists((x) => x.Id == idGoalEvent && x.IsComplited))
        {
            //Debug.Log($"Double add idGoalEvent:{idGoalEvent}");
        }
        else
        {
            isFirstUse = true;
            _loadedIdGoal.Add(new GoalEvent()
            {
                Id = idGoalEvent,
                IsComplited = false
            });
        }



        return isFirstUse;
    }

    private void OnUpdateItems()
    {
        _loadedIdGoal = _goalControllerHolder.LoadedIdGoal;

        List<GoalEvent> goalEvents = _loadedIdGoal.FindAll((x) => x.IsComplited == false);

        for (int i = 0; i < goalEvents.Count; i++)
        {
            ActiveGoal((TutorialEventType)goalEvents[i].Id);
        }
    }

    private void OnSave()
    {
        _goalControllerHolder.AddGoalEvent(_loadedIdGoal);
    }

    private void Initialization()
    {
        _goalControllerHolder.AddGoalEvent(_loadedIdGoal);
        _goalControllerHolder.OnSave += OnSave;
        _goalControllerHolder.OnUpdateItems += OnUpdateItems;
        _controlComplited.Initialization();
        _goals = _goalFactory.GetGoal();
    }

    private void SetInitializationGoal(int tempIdQuest)
    {

        string GoalText = _controlGoalLanguage.GetLanguage(tempIdQuest);
        GoalText = _ñontrolGoalTextIcon.CheckTagIcon(GoalText);
        _questViewUi.Initialization(tempIdQuest, GoalText);
    }

    private bool CheckActiveGoal(int tempIdQuest)
    {
        return _questViewUi.GetPanelQuestUi().Exists((x) => x.IdQuest == tempIdQuest);
    }

    private void ResetInitializationGoal(PanelQuestUi panelQuestUi)
    {
        string GoalText = _controlGoalLanguage.GetLanguage(panelQuestUi.IdQuest);
        GoalText = _ñontrolGoalTextIcon.CheckTagIcon(GoalText);
        panelQuestUi.Initialization(panelQuestUi.IdQuest, GoalText);
    }
}