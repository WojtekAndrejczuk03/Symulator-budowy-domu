using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>The moving part of a fence gate. Created by <see cref="FenceView"/>.</summary>
    public class GateLeaf : SwingingLeaf
    {
        private const float OpenAngle = 90f;

        public override string PromptName => "furtkę";

        /// <summary>Call with the leaf already standing in its closed position.</summary>
        public void Init()
        {
            Quaternion closed = transform.rotation;
            InitSwing(closed, closed * Quaternion.Euler(0f, OpenAngle, 0f));
        }
    }
}
