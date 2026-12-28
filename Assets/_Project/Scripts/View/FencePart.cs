using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Marks the scene object of a fence module, so a tool hitting one of its colliders knows
    /// which module it is. Created by <see cref="FenceView"/>.
    /// </summary>
    public class FencePart : MonoBehaviour
    {
        public FenceData Fence { get; private set; }

        /// <summary>Space taken by the module with the gate closed.</summary>
        public Bounds Bounds
        {
            get
            {
                float length = GridSettings.CellSize + FenceMesh.PostWidth;
                Vector3 size = Fence.Edge.Dir == EdgeDir.North
                    ? new Vector3(length, FenceMesh.PostHeight, FenceMesh.PostWidth)
                    : new Vector3(FenceMesh.PostWidth, FenceMesh.PostHeight, length);
                return new Bounds(GridMath.EdgeCenter(Fence.Edge, FenceMesh.PostHeight / 2f), size);
            }
        }

        public void Init(FenceData fence)
        {
            Fence = fence;
        }
    }
}
