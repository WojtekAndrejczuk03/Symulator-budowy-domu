using HouseBuilder.Model;
using HouseBuilder.View;
using UnityEngine;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Places a tool's label flat in front of a wall module, on the side the camera looks from,
    /// so neither the ceiling nor the wall of the upper storey can hide it.
    /// </summary>
    public static class WallLabel
    {
        private const float DistanceFromWall = 0.2f;
        private const float BelowWallTop = 0.4f;

        public static void Place(Transform label, EdgeId edge, float baseHeight, Vector3 cameraPosition)
        {
            Vector3 position = GridMath.EdgeCenter(edge, baseHeight + GridSettings.WallHeight - BelowWallTop);
            Vector3 normal = edge.Dir == EdgeDir.North ? Vector3.forward : Vector3.right;
            if (Vector3.Dot(cameraPosition - position, normal) < 0f)
            {
                normal = -normal;
            }

            label.SetPositionAndRotation(position + normal * (GridSettings.WallThickness / 2f + DistanceFromWall),
                Quaternion.LookRotation(-normal));
        }
    }
}
