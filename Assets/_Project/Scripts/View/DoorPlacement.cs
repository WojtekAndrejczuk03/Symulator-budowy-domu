using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Where a door leaf hangs: the hinge point on the floor and the leaf's rotation when closed and
    /// when open. The leaf lies against the wall face on the side it swings to, so when open it stands
    /// beside the opening instead of in it. Used by the building view and by the door tool's preview.
    /// </summary>
    public readonly struct DoorPlacement
    {
        public Vector3 Hinge { get; }
        public Quaternion Closed { get; }
        public Quaternion Open { get; }

        private DoorPlacement(Vector3 hinge, Quaternion closed, Quaternion open)
        {
            Hinge = hinge;
            Closed = closed;
            Open = open;
        }

        public static DoorPlacement For(WallData wall, float floorElevation)
        {
            EdgeId edge = wall.Edge;
            Vector3 along = edge.Dir == EdgeDir.North ? Vector3.right : Vector3.forward;
            Vector3 towardsOther = edge.Dir == EdgeDir.North ? Vector3.forward : Vector3.right;

            bool upperHinge = DoorOrientation.HingeAtUpperEnd(wall.Orientation);
            Vector3 swing = DoorOrientation.OpensTowardsOtherCell(wall.Orientation) ? towardsOther : -towardsOther;

            float halfOpening = WallStyle.OpeningWidth / 2f - WallStyle.LeafGap;
            float faceOffset = (GridSettings.WallThickness - WallStyle.LeafThickness) / 2f;

            Vector3 center = GridMath.EdgeCenter(edge, floorElevation);
            Vector3 hinge = center + along * (upperHinge ? halfOpening : -halfOpening) + swing * faceOffset;

            // Closed, the leaf points from the hinge across the opening; open, it points out of the wall.
            Vector3 closedDirection = upperHinge ? -along : along;
            return new DoorPlacement(hinge, LeafPointing(closedDirection), LeafPointing(swing));
        }

        // Rotation that turns the leaf's local +X (from hinge to free edge) into the given direction.
        private static Quaternion LeafPointing(Vector3 direction)
        {
            return Quaternion.LookRotation(Vector3.Cross(direction, Vector3.up), Vector3.up);
        }
    }
}
