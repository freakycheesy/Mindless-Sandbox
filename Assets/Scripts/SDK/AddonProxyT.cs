using UnityEngine.AddressableAssets;

namespace Mindless.Sandbox.SDK
{
    public abstract class AddonProxyT<T> : AddonProxy where T : AssetReference
    {
        public abstract T AssetReference { get; }
    }
}