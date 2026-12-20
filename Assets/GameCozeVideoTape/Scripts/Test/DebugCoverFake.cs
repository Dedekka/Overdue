using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using Zenject;

public class DebugCoverFake : MonoBehaviour
{
    private FakeInstallCover _fakeInstallCover;
    private List<Transform> _cloth = new();
    private List<Rack> _racks = new();
    private ManagerRack _managerRack;
    private bool _isActive = false;

    [Inject]
    public void Construct(ManagerRack managerRack)
    {
        _managerRack = managerRack;
    }

    private void Awake()
    {
        _fakeInstallCover = GameObject.FindFirstObjectByType<FakeInstallCover>(FindObjectsInactive.Include);

        FindCloth();
        Debug.Log($"FindCloth, {_cloth.Count}");
    }
    //SM_cloth_for_small
    //SM_cloth_for_big

    private void Update()
    {
        if (!Keyboard.current.altKey.isPressed) { return; }
        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            _isActive = !_isActive;
            ControlFakeInstallCover();
        }
    }

    private void ControlFakeInstallCover()
    {
        if (_isActive)
        {
            _fakeInstallCover.ActiveCover();
        }
        else
        {
            _fakeInstallCover.DeActiveCover();
        }
        ControlActiveCloth(!_isActive);
    }

    private void ControlActiveCloth(bool isActive)
    {
        for (int i = 0; i < _cloth.Count; i++)
        {
            _cloth[i].gameObject.SetActive(isActive);
        }
    }

    private void FindCloth()
    {
        _racks = GameObject.FindObjectsByType<Rack>(FindObjectsInactive.Include, FindObjectsSortMode.None).ToList();
        Debug.Log($"FindCloth, _managerRack, Count =  {_racks.Count}");

        for (int i = 0; i < _racks.Count; i++)
        {
            Transform Bodycloth = _managerRack.Racks[i].transform.Find("Body");
            Transform cloth = Bodycloth.Find("SM_cloth_for_small");

            if (cloth == null)
            {
                Debug.Log($"FindCloth, small = Null");
                cloth = Bodycloth.Find("SM_cloth_for_big");
            }

            if (cloth != null)
            {
                Debug.Log($"FindCloth, big != Null");
                _cloth.Add(cloth);
            }
        }
    }
}
