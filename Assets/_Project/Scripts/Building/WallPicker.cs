using HouseBuilder.Model;
using HouseBuilder.View;
using UnityEngine;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Finds the wall the player is aiming at. Walls are taller than the eyes, so the crosshair
    /// usually hits a wall's face before the floor: the ray is cast against colliders first and
    /// the hit point, pushed slightly into the wall, gives the edge. When the ray hits no wall,
    /// the cursor's nearest edge on the floor is used.
    /// </summary>
    public static class WallPicker
    {
        // How far behind the hit surface to look, so the point lies inside the wall's thickness.
        private const float PushIntoWall = 0.05f;

        private static readonly Vector3 ScreenCenter = new Vector3(0.5f, 0.5f, 0f);

        public static bool TryPick(Camera camera, GridCursor cursor, FloorData floor, float maxDistance,
            out WallData wall)
        {
            Ray ray = camera.ViewportPointToRay(ScreenCenter);
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
            {
                // A door leaf belongs to its wall, whichever way it is turned.
                var leaf = hit.collider.GetComponent<DoorLeaf>();
                if (leaf != null && leaf.Floor == floor.Level && floor.TryGetWall(leaf.Wall.Edge, out wall))
                {
                    return true;
                }

                // Walls of both storeys stand on the same edges; only the height tells them apart.
                Vector3 inside = hit.point - hit.normal * PushIntoWall;
                if (IsOnStorey(inside.y, floor.Level) && floor.TryGetWall(GridMath.NearestEdge(inside), out wall))
                {
                    return true;
                }
            }

            if (cursor.HasTarget && floor.TryGetWall(cursor.Edge, out wall))
            {
                return true;
            }

            wall = default;
            return false;
        }

        // Walls of a storey reach from the bottom of its slab to the bottom of the next one.
        private static bool IsOnStorey(float height, int level)
        {
            float bottom = GridMath.FloorElevation(level) - GridSettings.SlabThickness;
            return height >= bottom && height < bottom + GridSettings.FloorHeight;
        }
    }
}
