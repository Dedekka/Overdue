using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading.Tasks;
using UnityEngine;

public class DecorSlotEffect
{
    public async UniTask ActiveEffect(GameObject item)
    {
        Debug.Log("start ActiveEffect");
        await ChangeScale(item).Play().AsyncWaitForCompletion();
        Debug.Log("End ActiveEffect");
    }

    private Tweener ChangeScale(GameObject item)
    {
        Tweener tweener = item.transform
            .DOScale(1, 0.5f)
            .From(0.2f)
            .SetEase(Ease.InOutBack)
            .SetLink(item);
        return tweener;
    }
}