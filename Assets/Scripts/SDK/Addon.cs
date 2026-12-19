using UnityEngine;

namespace Mindless.Sandbox.SDK
{
    [CreateAssetMenu(fileName = "New Addon", menuName = "Mindless Sandbox/Addon/Create Addon")]
    public class Addon : AddonProxy
    {
        public string addonAuthor;
        public string addonName;
        public AddonProp[] props;
        public AddonLevel[] levels;
    }
}