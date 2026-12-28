using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Meshes and placement of stairs. In local space the climb goes along +Z from the origin,
    /// centered on X, with height 0 on the storey's floor surface. All stairs share the same meshes.
    /// </summary>
    public static class StairsMesh
    {
        private const int StepCount = 15;
        private const float Length = StairsData.LengthInCells * GridSettings.CellSize;
        private const float HalfWidth = GridSettings.CellSize / 2f;
        private const float StepHeight = GridSettings.FloorHeight / StepCount;
        private const float StepDepth = Length / StepCount;

        /// <summary>The visible steps, solid down to the floor.</summary>
        public static void Build(Mesh mesh)
        {
            var data = new MeshData();
            for (int i = 0; i < StepCount; i++)
            {
                data.AddBox(
                    new Vector3(-HalfWidth, 0f, i * StepDepth),
                    new Vector3(HalfWidth, (i + 1) * StepHeight, (i + 1) * StepDepth));
            }

            data.ApplyTo(mesh);
        }

        /// <summary>
        /// A smooth ramp over the front edges of the steps, so walking up does not shake the camera.
        /// Convex; only its corner points matter.
        /// </summary>
        public static void BuildCollider(Mesh mesh)
        {
            var data = new MeshData();
            float rampEnd = Length - StepDepth;
            const float top = GridSettings.FloorHeight;

            Vector3 Left(float height, float z) => new Vector3(-HalfWidth, height, z);
            Vector3 Right(float height, float z) => new Vector3(HalfWidth, height, z);

            Vector3 rampNormal = new Vector3(0f, rampEnd, -(top - StepHeight)).normalized;
            data.AddQuad(Vector3.back, Left(0f, 0f), Left(StepHeight, 0f), Right(StepHeight, 0f), Right(0f, 0f));
            data.AddQuad(rampNormal, Left(StepHeight, 0f), Left(top, rampEnd), Right(top, rampEnd),
                Right(StepHeight, 0f));
            data.AddQuad(Vector3.up, Left(top, rampEnd), Left(top, Length), Right(top, Length), Right(top, rampEnd));
            data.AddQuad(Vector3.forward, Right(0f, Length), Right(top, Length), Left(top, Length), Left(0f, Length));
            data.ApplyTo(mesh);
        }

        /// <summary>World position of the middle of the lowest step's front edge.</summary>
        public static Vector3 Position(StairsData stairs, int level)
        {
            var forward = new Vector3(stairs.Step.x, 0f, stairs.Step.y);
            return GridMath.CellCenter(stairs.Start, GridMath.FloorElevation(level))
                   - forward * (GridSettings.CellSize / 2f);
        }

        public static Quaternion Rotation(StairsData stairs) => Quaternion.Euler(0f, stairs.Direction * 90f, 0f);
    }
}
