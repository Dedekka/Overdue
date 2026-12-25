using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class DebugSpawnPresent : MonoBehaviour
{
    [SerializeField] private TMP_InputField _one;
    [SerializeField] private TMP_InputField _two;
    [SerializeField] private TMP_InputField _three;

    private PresentEventManager _realizerPresent;
    private PresentEffect _presentEffect;

    [Inject]
    public void Construct(PresentEventManager realizerPresent, PresentEffect presentEffect)
    {
        _realizerPresent = realizerPresent;
        _presentEffect = presentEffect;
    }

    // Update is called once per frame
    private void Update()
    {
        if (!Keyboard.current.shiftKey.isPressed) { return; }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            SpawnPresent(GetId(_one, 1));
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            SpawnPresent(GetId(_two, 3));
        }

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            SpawnPresent(GetId(_three, 6));
        }
    }

    private void SpawnPresent(int IDPresent)
    {
        PresentEvent presentEvent = new PresentEvent()
        {
            IDCassette = 0,
            IDPresent = IDPresent
        };
        _realizerPresent.SetCallData(presentEvent);
        _presentEffect.SetCallData(presentEvent);
        _presentEffect.ActivationPresentEffect();
        _realizerPresent.ActiveEvent(false);
    }

    private int GetId(TMP_InputField inputField, int id)
    {
        int idPresent = int.TryParse(inputField.text, out idPresent) ? idPresent : id;

        return idPresent;
    }
}
