using System.Collections.Generic;
using HouseBuilder.Building;
using HouseBuilder.Model;
using UnityEngine;
using UnityEngine.Rendering;

namespace HouseBuilder.View
{
    /// <summary>
    /// Grass on and around the plot, drawn with GPU instancing, without a GameObject per tuft.
    /// The tufts stand in chunks that are skipped when far away. Grass disappears under the foundation
    /// and comes back when the foundation is removed; in build mode it is lower, so it does not hide the grid.
    /// </summary>
    public class GrassField : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private Camera _camera;
        [SerializeField] private Material _material;
        [SerializeField, Range(1, 5)] private int _tuftsPerCell = 4;
        [SerializeField] private int _marginInCells = 14;
        [SerializeField, Range(0f, 1f)] private float _buildModeHeight = 0.4f;

        private const int ChunkSize = 10;
        private const int BladesPerTuft = 6;
        private const float BladeWidth = 0.075f;
        private const float TuftRadius = 0.13f;
        private const int Seed = 1234;

        // Walls stand out of the foundation; no grass may grow through them.
        private const float WallClearance = GridSettings.WallThickness / 2f + TuftRadius;

        private static readonly int BladeHeightId = Shader.PropertyToID("_BladeHeight");
        private static readonly int HeightScaleId = Shader.PropertyToID("_HeightScale");
        private static readonly int FadeEndId = Shader.PropertyToID("_FadeEnd");

        private readonly List<Chunk> _chunks = new List<Chunk>();
        private Mesh _mesh;
        private MaterialPropertyBlock _properties;
        private float _drawDistance;

        private sealed class Chunk
        {
            public Bounds Bounds;
            public Matrix4x4[] All;
            public Matrix4x4[] Visible;
            public int VisibleCount;
        }

        // Start, not Awake: the controller creates the building data in its Awake.
        private void Start()
        {
            _properties = new MaterialPropertyBlock();
            _drawDistance = _material.GetFloat(FadeEndId);
            _mesh = CreateTuft(_material.GetFloat(BladeHeightId));
            CreateChunks();

            _controller.Building.BuildingChanged += OnBuildingChanged;
            _controller.StateChanged += OnStateChanged;
            OnBuildingChanged(0);
            OnStateChanged();
        }

        private void OnDestroy()
        {
            if (_controller != null && _controller.Building != null)
            {
                _controller.Building.BuildingChanged -= OnBuildingChanged;
                _controller.StateChanged -= OnStateChanged;
            }

            Destroy(_mesh);
        }

        private void OnStateChanged()
        {
            _properties.SetFloat(HeightScaleId, _controller.IsBuildMode ? _buildModeHeight : 1f);
        }

        private void OnBuildingChanged(int level)
        {
            if (level != 0)
            {
                return;
            }

            FloorData ground = _controller.Building.GetFloor(0);
            foreach (Chunk chunk in _chunks)
            {
                chunk.VisibleCount = 0;
                foreach (Matrix4x4 tuft in chunk.All)
                {
                    if (!IsUnderHouse(ground, tuft.GetPosition()))
                    {
                        chunk.Visible[chunk.VisibleCount++] = tuft;
                    }
                }
            }
        }

        /// <summary>True if a plant at the position would grow into the foundation or its walls.</summary>
        public static bool IsUnderHouse(FloorData ground, Vector3 position)
        {
            for (int x = -1; x <= 1; x += 2)
            {
                for (int z = -1; z <= 1; z += 2)
                {
                    Vector3 corner = position + new Vector3(x, 0f, z) * WallClearance;
                    if (ground.HasCell(GridMath.WorldToCell(corner)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void Update()
        {
            Vector3 eye = _camera.transform.position;
            foreach (Chunk chunk in _chunks)
            {
                if (chunk.VisibleCount == 0 || chunk.Bounds.SqrDistance(eye) > _drawDistance * _drawDistance)
                {
                    continue;
                }

                var parameters = new RenderParams(_material)
                {
                    worldBounds = chunk.Bounds,
                    matProps = _properties,
                    receiveShadows = true,
                    shadowCastingMode = ShadowCastingMode.Off
                };
                Graphics.RenderMeshInstanced(parameters, _mesh, 0, chunk.Visible, chunk.VisibleCount);
            }
        }

        private void CreateChunks()
        {
            var random = new System.Random(Seed);
            float Next(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());

            int from = -_marginInCells;
            int to = GridSettings.PlotSize + _marginInCells;
            float size = GridSettings.CellSize;

            for (int chunkX = from; chunkX < to; chunkX += ChunkSize)
            {
                for (int chunkZ = from; chunkZ < to; chunkZ += ChunkSize)
                {
                    int endX = Mathf.Min(chunkX + ChunkSize, to);
                    int endZ = Mathf.Min(chunkZ + ChunkSize, to);
                    var tufts = new Matrix4x4[(endX - chunkX) * (endZ - chunkZ) * _tuftsPerCell];
                    for (int i = 0; i < tufts.Length; i++)
                    {
                        var position = new Vector3(Next(chunkX, endX) * size, 0f, Next(chunkZ, endZ) * size);
                        float width = Next(0.8f, 1.3f);
                        tufts[i] = Matrix4x4.TRS(position, Quaternion.Euler(0f, Next(0f, 360f), 0f),
                            new Vector3(width, Next(0.55f, 1f), width));
                    }

                    var min = new Vector3(chunkX, 0f, chunkZ) * size;
                    var max = new Vector3(endX * size, 1f, endZ * size);
                    var bounds = new Bounds();
                    bounds.SetMinMax(min - Vector3.one * TuftRadius, max + Vector3.one * TuftRadius);
                    _chunks.Add(new Chunk
                    {
                        Bounds = bounds, All = tufts, Visible = new Matrix4x4[tufts.Length]
                    });
                }
            }
        }

        // Blades leaning out of the middle, each a tapered strip bent halfway up.
        private static Mesh CreateTuft(float height)
        {
            var data = new MeshData();
            for (int i = 0; i < BladesPerTuft; i++)
            {
                Quaternion turn = Quaternion.Euler(0f, 360f * i / BladesPerTuft, 0f);
                Vector3 outward = turn * Vector3.forward;
                Vector3 side = turn * Vector3.right * (BladeWidth / 2f);
                float bladeHeight = height * (i % 2 == 0 ? 1f : 0.75f);

                Vector3 root = outward * (TuftRadius * 0.3f);
                Vector3 middle = outward * (TuftRadius * 0.55f) + Vector3.up * (bladeHeight * 0.55f);
                Vector3 tip = outward * TuftRadius + Vector3.up * bladeHeight;

                int a = data.AddVertex(root - side, Vector3.up);
                int b = data.AddVertex(root + side, Vector3.up);
                int c = data.AddVertex(middle - side * 0.9f, Vector3.up);
                int d = data.AddVertex(middle + side * 0.9f, Vector3.up);
                int e = data.AddVertex(tip, Vector3.up);
                data.AddTriangle(a, c, b);
                data.AddTriangle(b, c, d);
                data.AddTriangle(c, e, d);
            }

            var mesh = new Mesh { name = "GrassTuft" };
            data.ApplyTo(mesh);
            return mesh;
        }
    }
}
