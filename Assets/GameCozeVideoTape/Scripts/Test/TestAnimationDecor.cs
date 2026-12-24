using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class TestAnimationDecor : MonoBehaviour
{
    public GameObject _item;

   

    public async UniTask ActiveEffect()
    {
        Debug.Log("start ActiveEffect");
        _item.SetActive(true);
        //Tweener tweener = ChangeScale();
        //await tweener.Play().AsyncWaitForCompletion();
        await ChangeScale().Play().AsyncWaitForCompletion();
        Debug.Log("End ActiveEffect");
    }

    private Tweener ChangeScale()
    {
        Tweener tweener = _item.transform
            .DOScale(1, 0.5f)
            .From(0.2f)
            .SetEase(Ease.InOutBack)
            .SetLink(_item);
        return tweener;
    }

    [ContextMenu("ActiveTestEffect")]
    private void ActiveTestEffect()
    {
        ActiveEffect().Forget();
    }
}
