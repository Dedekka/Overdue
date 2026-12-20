using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public sealed class StorefrontGradeFeature : FullScreenPassRendererFeature
{
    private const string StoreScene = "Assets/GameCozeVideoTape/Scenes/Game.unity";

    public override void AddRenderPasses(ScriptableRenderer renderer, ref RenderingData renderingData)
    {
        if (SceneManager.GetActiveScene().path == StoreScene &&
            renderingData.cameraData.renderType == CameraRenderType.Base)
        {
            base.AddRenderPasses(renderer, ref renderingData);
        }
    }
}
