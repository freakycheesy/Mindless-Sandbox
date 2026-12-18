using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Mindless.Sandbox.SDK
{
    public class AssetReferenceScene : AssetReference
    {
        public override bool ValidateAsset(string path)
        {
            return path.Contains(".unity");
        }
    }
}