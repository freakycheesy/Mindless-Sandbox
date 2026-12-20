using UnityEngine;

namespace Mindless.Sandbox.SDK
{
    [CreateAssetMenu(fileName = "New Addon Level", menuName = "Mindless Sandbox/Addon/Create Addon Level")]
    public class AddonLevel : AddonProxyT<AssetReferenceScene>
    {
        public string levelName;
        public Sprite levelIcon;
        public AssetReferenceScene sceneReference;

        public override AssetReferenceScene AssetReference => sceneReference;
    }
}