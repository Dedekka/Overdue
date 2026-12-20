using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class DebugReturnTape : MonoBehaviour
{
    private PresentEventManager _realizerReturned;
    private PresentEffect _presentEffect;

    [Inject]
    public void Construct(PresentEventManager realizerReturned, PresentEffect presentEffect)
    {
        _realizerReturned = realizerReturned;
        _presentEffect = presentEffect;
    }

    private void Update()
    {
        if (!Keyboard.current.altKey.isPressed) { return; }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            Debug.Log("DebugReturnTape");
            ReturnedTape();
        }
    }

    private void ReturnedTape()
    {
        int IDPresent = Random.Range(1, 100);
        Debug.Log($"DebugReturnTape, ReturnedTape {IDPresent}");
        PresentEvent presentEvent = new PresentEvent()
        {
            IDCassette = IDPresent,
            IDPresent = 0
        };
        _realizerReturned.SetCallData(presentEvent);
        _presentEffect.SetCallData(presentEvent);
        _presentEffect.ActivationPresentEffect();
        _realizerReturned.ActiveEvent(false);
    }
}