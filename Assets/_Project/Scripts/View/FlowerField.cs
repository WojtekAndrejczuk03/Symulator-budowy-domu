using System.Collections.Generic;
using HouseBuilder.Building;
using HouseBuilder.Model;
using UnityEngine;
using UnityEngine.Rendering;

namespace HouseBuilder.View
{
    /// <summary>
    /// Small groups of flowers in the grass, drawn with GPU instancing like the grass. Every group has one
    /// color. Flowers disappear under the foundation and come back when it is removed.
    /// </summary>
    public class FlowerField : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;

        // One kind of flower per material.
        [SerializeField] private Material[] _petals;
        [SerializeField] private Material _middle;
        [SerializeField] private int _groupCount = 170;
        [SerializeField] private int _marginInCells = 14;

        private const int Seed = 77;
        private const int SmallestGroup = 2;
        private const int LargestGroup = 5;
        private const float GroupRadius = 0.7f;

        private const int PetalCount = 6;
        private const float Height = 0.24f;
        private const float PetalDistance = 0.062f;
        private const int Rings = 4;
        private const int Segments = 8;

        private const int PetalSubmesh = 0;
        private const int MiddleSubmesh = 1;

        private static readonly Vector3 PetalRadii = new Vector3(0.034f, 0.018f, 0.052f);
        private static readonly Vector3 MiddleRadii = new Vector3(0.036f, 0.026f, 0.036f);

        private Mesh _mesh;
        private List<Matrix4x4>[] _all;
        private List<Matrix4x4>[] _visible;
        private Bounds _bounds;

        // Start, not Awake: the controller creates the building data in its Awake.
        private void Start()
        {
            _mesh = CreateFlower();
            PlaceFlowers();
            _controller.Building.BuildingChanged += OnBuildingChanged;
            OnBuildingChanged(0);
        }

        private void OnDestroy()
        {
            if (_controller != null && _controller.Building != null)
            {
                _controller.Building.BuildingChanged -= OnBuildingChanged;
            }

            Destroy(_mesh);
        }

        private void OnBuildingChanged(int level)
        {
            if (level != 0)
            {
                return;
            }

            for (int kind = 0; kind < _all.Length; kind++)
            {
                _visible[kind].Clear();
                foreach (Matrix4x4 flower in _all[kind])
                {
                    if (!GrassField.IsUnderHouse(_controller.Building.GetFloor(0), flower.GetPosition()))
                    {
                        _visible[kind].Add(flower);
                    }
                }
            }
        }

        private void Update()
        {
            for (int kind = 0; kind < _visible.Length; kind++)
            {
                if (_visible[kind].Count > 0)
                {
                    Draw(_petals[kind], PetalSubmesh, _visible[kind]);
                    Draw(_middle, MiddleSubmesh, _visible[kind]);
                }
            }
        }

        private void Draw(Material material, int submesh, List<Matrix4x4> flowers)
        {
            var parameters = new RenderParams(material)
            {
                worldBounds = _bounds,
                receiveShadows = true,
                shadowCastingMode = ShadowCastingMode.Off
            };
            Graphics.RenderMeshInstanced(parameters, _mesh, submesh, flowers);
        }

        private void PlaceFlowers()
        {
            var random = new System.Random(Seed);
            float Next(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());

            _all = new List<Matrix4x4>[_petals.Length];
            _visible = new List<Matrix4x4>[_petals.Length];
            for (int kind = 0; kind < _petals.Length; kind++)
            {
                _all[kind] = new List<Matrix4x4>();
                _visible[kind] = new List<Matrix4x4>();
            }

            float from = -_marginInCells * GridSettings.CellSize;
            float to = (GridSettings.PlotSize + _marginInCells) * GridSettings.CellSize;
            for (int group = 0; group < _groupCount; group++)
            {
                var center = new Vector3(Next(from, to), 0f, Next(from, to));
                int count = random.Next(SmallestGroup, LargestGroup + 1);
                for (int i = 0; i < count; i++)
                {
                    var offset = new Vector3(Next(-GroupRadius, GroupRadius), 0f, Next(-GroupRadius, GroupRadius));

                    // Tilted a bit, each to another side.
                    Quaternion rotation = Quaternion.Euler(Next(-22f, 22f), Next(0f, 360f), Next(-22f, 22f));
                    _all[group % _petals.Length].Add(Matrix4x4.TRS(center + offset, rotation,
                        Vector3.one * Next(0.8f, 1.35f)));
                }
            }

            _bounds.SetMinMax(new Vector3(from, 0f, from) - Vector3.one, new Vector3(to, 0f, to) + Vector3.one);
        }

        // Petals around a round middle. The stem would be hidden in the grass, so there is none.
        private static Mesh CreateFlower()
        {
            var data = new MeshData(2);
            BlobMesh.Append(data, Vector3.up * (Height + 0.012f), MiddleRadii, Rings, Segments, MiddleSubmesh);
            for (int i = 0; i < PetalCount; i++)
            {
                var petal = new MeshData();
                BlobMesh.Append(petal, Vector3.forward * PetalDistance, PetalRadii, Rings, Segments);
                data.AddRotated(petal, Quaternion.Euler(0f, 360f * i / PetalCount, 0f), Vector3.up * Height,
                    PetalSubmesh);
            }

            var mesh = new Mesh { name = "Flower" };
            data.ApplyTo(mesh);
            return mesh;
        }
    }
}
