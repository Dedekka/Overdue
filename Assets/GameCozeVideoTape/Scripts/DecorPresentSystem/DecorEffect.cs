using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UIElements;

public class DecorEffect
{
    private ParticleSystem _decorInstallParticle;

    public DecorEffect(ParticleSystem decorInstall)
    {
        _decorInstallParticle = decorInstall;
    }

    

    //public void ActiveEffect()
    //{
    //    _decorInstallParticle.Play();
    //}

    public async UniTask ActiveEffect(GameObject item, Transform position)
    {
        Debug.Log("start ActiveEffect");
        SetPosition(position);
        _decorInstallParticle.Play();

      Vector3 _localScale = item.transform.localScale;

        await ChangeScale(item, _localScale).Play().AsyncWaitForCompletion();
        Debug.Log("End ActiveEffect");
    }

    private Tweener ChangeScale(GameObject item,Vector3 localScale)
    {
        Tweener tweener = item.transform
            .DOScale(localScale, 0.5f)
            .From(0.2f)
            .SetEase(Ease.InOutBack)
            .SetLink(item);
        return tweener;
    }

    private void SetPosition(Transform Position)
    {
        _decorInstallParticle.transform.position = Position.position;
    }
}