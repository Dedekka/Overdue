using UnityEngine;

public class ConditionScroll : Condition
{
    private InventoryCassette _listenerInventory;
    private bool isComplited;
    
    public override void Initialization(GoalController goalController)
    {
        base.Initialization(goalController);
        _listenerInventory = goalController.GoalContext.ListenerInventory.InventorySlot;
        isComplited = false;
        SetSub();
        Debug.Log($"{this.GetType()} Initialization");
    }
    
    public override bool CheckComplited()
    {
        return isComplited;
    }

    protected override void SetSub()
    {
        _listenerInventory.OnScroll += OnScroll;
    }

    protected override void SetUnSub()
    {
        _listenerInventory.OnScroll -= OnScroll;
    }

    private void OnScroll()
    {
        CheckCondition();
    }

    private void CheckCondition()
    {
        isComplited = true;
        SetUnSub();
        Complited();
    }

}
