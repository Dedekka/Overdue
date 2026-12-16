using UnityEngine;
using Zenject;

public class DebugInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        FindSub();
    }

    private void FindSub()
    {
        Container.Bind<ControlDebugTool>()
          .AsSingle();
        
    }
}