using UnityEngine;

namespace Mindless.Sandbox.SDK
{
    [CreateAssetMenu(fileName = "New Addon Prop", menuName = "Mindless Sandbox/Addon/Create Addon Proxy")]
    public class AddonProxy : ScriptableObject
    {
        public string id;
    }
}