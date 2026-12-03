using UnityEngine;

public class RealizerPresent
{
    private PresentSpawner _presentSpawner;
    private PackageSystem _packageSystem;
    private Present _currentPresent;
    private PresentEvent _callData;

    public RealizerPresent(PresentSpawner presentSpawner, PackageSystem packageSystem)
    {
        _presentSpawner = presentSpawner;
        _packageSystem = packageSystem;
    }

    public void SetCallData(PresentEvent callData)
    {
        _callData = callData;
        ActiveEvent();
    }

    private void ActiveEvent()
    {
        _currentPresent = _presentSpawner.CreatePresent(_callData.IDPresent);
        _packageSystem.SetPackage(_currentPresent);
    }
}