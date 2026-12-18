using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Mindless.Sandbox.SDK
{
    [CreateAssetMenu(fileName = "New Addon Prop", menuName = "Mindless Sandbox/Addon/Create Addon Prop")]
    public class AddonProp : AddonProxy
    {
        public string propName;
        public AssetReferenceGameObject prefabReference;
    }
}