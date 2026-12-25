using UnityEngine;

public class DecorMultyTrigger : BazeInteracteble
{
    private DecorSlot _decorSlot;

    public void Initialization(DecorSlot decorSlot)
    {
        _decorSlot = decorSlot;
    }

    protected override void Interact()
    {
        Debug.Log($"DecorSlot:{gameObject.name}, Interact");
        _decorSlot.BaseInteract();
    }
}
