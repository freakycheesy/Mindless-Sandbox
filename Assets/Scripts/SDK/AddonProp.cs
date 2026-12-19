using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Mindless.Sandbox.SDK
{
    [CreateAssetMenu(fileName = "New Addon Prop", menuName = "Mindless Sandbox/Addon/Create Addon Prop")]
    public class AddonProp : AddonProxyT<AssetReferenceGameObject>
    {
        public string propName;
        public AssetReferenceGameObject prefabReference;

        public override AssetReferenceGameObject AssetReference => prefabReference;
    }
}