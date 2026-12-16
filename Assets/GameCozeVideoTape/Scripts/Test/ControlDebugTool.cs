using UnityEngine;
using Zenject;

public class ControlDebugTool 
{
    private DiContainer _container;
    private string DebugToolsPath = "DebugTools";
    private bool _isActive = false;

    public ControlDebugTool(DiContainer container)
    {
        _container = container;
    }

    public void ActiveTools()
    {
        if (_isActive) {return;}
        _isActive = true;
        Tools();
    }

    private void Tools()
    {
        GameObject gameObject = Resources.Load(DebugToolsPath) as GameObject;
        GameObject tempPresent = _container.InstantiatePrefab(gameObject, Vector3.zero, Quaternion.identity, null);
    }
}
