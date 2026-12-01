using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TutorialInstaller : MonoInstaller
{
    [Header("PanelTutorialUi")]
    [SerializeField] private List<PageButton> _pageButtons;

    public override void InstallBindings()
    {
        BindTutorialControl();
    }

    private void BindTutorialControl()
    {
     

        Container.Bind<TutorialsButton>()
            .AsSingle()
            .WithArguments(_pageButtons);

   

        Container.BindInterfacesAndSelfTo<TutorialControlPanelSettings>()
           .AsSingle();
    }
}