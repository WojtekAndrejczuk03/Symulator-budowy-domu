using System;
using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Builds the mesh of all walls of a storey from rounded boxes. Collinear modules are merged into
    /// runs (see <see cref="WallRuns"/>), so a straight wall is one piece instead of a block per meter.
    /// Each run reaches half a wall thickness past its ends, which fills corners, T-joints and free ends.
    /// Windows and doors are openings in the run with a frame around them; a window also gets a sill,
    /// a glass pane and, in some variants, bars dividing it. Door leaves move, so they are separate objects
    /// (see <see cref="DoorLeafMesh"/>).
    ///
    /// Local height 0 is the storey's floor surface. Walls start at the bottom of the slab:
    /// the outer half of an exterior wall overhangs the slab edge and must reach the ground.
    /// The mesh has one submesh per material, see the *Submesh constants.
    /// </summary>
    public static class WallMeshBuilder
    {
        public const int WallSubmesh = 0;
        public const int FrameSubmesh = 1;
        public const int GlassSubmesh = 2;
        public const int WoodSubmesh = 3;
        public const int PeachSubmesh = 4;
        public const int BrickSubmesh = 5;
        public const int SubmeshCount = 6;

        /// <summary>Submesh of walls with the given finish.</summary>
        public static int FinishSubmesh(WallFinish finish) => finish switch
        {
            WallFinish.Cream => WallSubmesh,
            WallFinish.Peach => PeachSubmesh,
            WallFinish.Brick => BrickSubmesh,
            _ => throw new ArgumentOutOfRangeException(nameof(finish), finish, null)
        };

        public static void Build(Mesh mesh, IReadOnlyCollection<WallData> walls)
        {
            var data = new MeshData(SubmeshCount);
            foreach (WallRun run in WallRuns.Build(walls))
            {
                new RunBuilder(data, run).Build();
            }

            data.ApplyTo(mesh);
        }

        /// <summary>
        /// Places boxes in run coordinates: "along" from the run's start vertex, height from the floor
        /// surface, centered across the run's grid line.
        /// </summary>
        private readonly struct RunBuilder
        {
            // A hair above the bottom of the slab, so the two do not flicker where they overlap.
            private const float Bottom = -GridSettings.SlabThickness + 0.002f;
            private const float Top = GridSettings.WallHeight;
            private const float Thickness = GridSettings.WallThickness;

            // Ends of runs stay just behind the face of a perpendicular wall and tops differ by a hair,
            // so where walls with different finishes overlap in a corner, their surfaces do not flicker.
            private const float RunEnd = Thickness / 2f - 0.003f;
            private const float TopStep = 0.002f;

            private readonly MeshData _data;
            private readonly WallRun _run;
            private readonly Vector3 _origin;
            private readonly bool _alongX;

            public RunBuilder(MeshData data, WallRun run)
            {
                _data = data;
                _run = run;
                _origin = new Vector3(run.Start.x, 0f, run.Start.y) * GridSettings.CellSize;
                _alongX = run.Dir == EdgeDir.North;
            }

            public void Build()
            {
                float size = GridSettings.CellSize;
                float runEnd = _run.Length * size;
                float cursor = -RunEnd;

                for (int i = 0; i < _run.Length; i++)
                {
                    WallData wall = _run.Walls[i];
                    if (i > 0 && wall.Finish != _run.Walls[i - 1].Finish)
                    {
                        WallPiece(cursor, i * size, Bottom, Top, _run.Walls[i - 1].Finish);
                        cursor = i * size;
                    }

                    WallModule module = wall.Module;
                    if (module == WallModule.Solid)
                    {
                        continue;
                    }

                    float center = (i + 0.5f) * size;
                    float from = center - WallStyle.OpeningWidth / 2f;
                    float to = center + WallStyle.OpeningWidth / 2f;

                    // Full-height wall up to the opening, then the pieces around the opening itself.
                    WallPiece(cursor, from, Bottom, Top, wall.Finish);
                    if (module == WallModule.Window)
                    {
                        AddWindow(from, to, wall.Variant, wall.Finish);
                    }
                    else
                    {
                        AddDoor(from, to, wall.Finish);
                    }

                    cursor = to;
                }

                WallPiece(cursor, runEnd + RunEnd, Bottom, Top, _run.Walls[_run.Length - 1].Finish);
            }

            private void AddWindow(float from, float to, int variant, WallFinish finish)
            {
                float sillTop = SillHeight(variant);
                float sillBottom = sillTop - WallStyle.SillThickness;

                // Wall below the sill and above the opening; their tops and bottoms hide under the sill and frame.
                WallPiece(from - WallStyle.PieceOverlap, to + WallStyle.PieceOverlap, Bottom,
                    (sillBottom + sillTop) / 2f, finish);
                WallPiece(from - WallStyle.PieceOverlap, to + WallStyle.PieceOverlap, WallStyle.OpeningTop, Top,
                    finish);

                AddFrame(from, to, sillTop, FrameSubmesh);

                float sillOuter = WallStyle.FrameWidth + WallStyle.SillSideOverhang;
                Box(from - sillOuter, to + sillOuter, sillBottom, sillTop, Thickness + 2f * WallStyle.SillOverhang,
                    WallStyle.FrameRadius, FrameSubmesh);

                Box(from, to, sillTop, WallStyle.OpeningTop, WallStyle.GlassThickness, 0f, GlassSubmesh);

                if (variant == 1)
                {
                    return; // one large pane
                }

                float middle = (from + to) / 2f;
                float halfBar = WallStyle.MuntinWidth / 2f;
                Box(middle - halfBar, middle + halfBar, sillTop, WallStyle.OpeningTop, WallStyle.MuntinDepth,
                    WallStyle.FrameRadius / 2f, FrameSubmesh);

                int crossBars = CrossBars(variant);
                for (int i = 1; i <= crossBars; i++)
                {
                    float height = Mathf.Lerp(sillTop, WallStyle.OpeningTop, i / (crossBars + 1f));
                    Box(from, to, height - halfBar, height + halfBar, WallStyle.MuntinDepth,
                        WallStyle.FrameRadius / 2f, FrameSubmesh);
                }
            }

            private static float SillHeight(int variant) => variant switch
            {
                2 => WallStyle.LowSillHeight,
                3 => WallStyle.HighSillHeight,
                _ => WallStyle.WindowSillHeight
            };

            private static int CrossBars(int variant) => variant switch
            {
                0 => 1,
                2 => 2,
                _ => 0
            };

            private void AddDoor(float from, float to, WallFinish finish)
            {
                // Threshold from the ground up to the floor surface, and the wall above the opening.
                WallPiece(from - WallStyle.PieceOverlap, to + WallStyle.PieceOverlap, Bottom, 0f, finish);
                WallPiece(from - WallStyle.PieceOverlap, to + WallStyle.PieceOverlap, WallStyle.OpeningTop, Top,
                    finish);

                AddFrame(from, to, 0f, WoodSubmesh);
            }

            // Frame bars on both sides and over the opening, standing out from both wall faces.
            // They sit outside the opening, so they never narrow it, and cover the seams around it.
            private void AddFrame(float from, float to, float bottom, int submesh)
            {
                const float width = WallStyle.FrameWidth;
                const float depth = Thickness + 2f * WallStyle.FrameProtrusion;
                const float top = WallStyle.OpeningTop + width;

                Box(from - width, from, bottom, top, depth, WallStyle.FrameRadius, submesh);
                Box(to, to + width, bottom, top, depth, WallStyle.FrameRadius, submesh);
                Box(from - width, to + width, WallStyle.OpeningTop, top, depth, WallStyle.FrameRadius, submesh);
            }

            private void WallPiece(float from, float to, float bottom, float top, WallFinish finish)
            {
                Box(from, to, bottom, top - (int)finish * TopStep, Thickness, WallStyle.WallRadius,
                    FinishSubmesh(finish));
            }

            private void Box(float from, float to, float bottom, float top, float depth, float radius, int submesh)
            {
                float length = to - from;
                if (length <= 0f || top <= bottom)
                {
                    return;
                }

                Vector3 along = _alongX ? Vector3.right : Vector3.forward;
                Vector3 center = _origin + along * ((from + to) / 2f) + Vector3.up * ((bottom + top) / 2f);
                Vector3 size = _alongX
                    ? new Vector3(length, top - bottom, depth)
                    : new Vector3(depth, top - bottom, length);

                RoundedBoxMesh.Append(_data, center, size, radius, WallStyle.RoundingSegments, submesh);
            }
        }
    }
}
