using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;
using UnityEngine.Rendering;

namespace HouseBuilder.View
{
    /// <summary>
    /// Trees, bushes and hills around the plot. Everything is generated from rounded shapes when the
    /// scene starts, always the same for a given seed. The plot itself stays empty, so scenery never
    /// gets in the way of building; tools ignore it because of its layer.
    /// </summary>
    public class Scenery : MonoBehaviour
    {
        [SerializeField] private Material _wood;
        [SerializeField] private Material _leavesDark;
        [SerializeField] private Material _leavesLight;
        [SerializeField] private Material _flowers;
        [SerializeField] private int _seed = 7;
        [SerializeField] private int _treeCount = 120;
        [SerializeField] private int _bushCount = 70;
        [SerializeField] private int _hillCount = 16;

        // Distances from the edge of the plot, in meters.
        private const float NearestTree = 3f;
        private const float FarthestTree = 38f;
        private const float NearestBush = 1.5f;
        private const float FarthestBush = 22f;
        private const float HillDistance = 62f;

        private const float Spacing = 2.6f;
        private const int AttemptsPerPlant = 10;

        private const int WoodSubmesh = 0;
        private const int DarkSubmesh = 1;
        private const int LightSubmesh = 2;
        private const int FlowerSubmesh = 3;
        private const int SubmeshCount = 4;

        private const int FlowersPerBlob = 5;
        private const float FlowerRadius = 0.07f;

        private const int Rings = 10;
        private const int Segments = 16;
        private const float TrunkHeight = 1.7f;
        private const float TrunkWidth = 0.38f;

        private readonly List<Mesh> _meshes = new List<Mesh>();
        private readonly List<Vector2> _taken = new List<Vector2>();
        private System.Random _random;

        private static float PlotLength => GridSettings.PlotSize * GridSettings.CellSize;

        private void Start()
        {
            _random = new System.Random(_seed);
            Mesh[] trees = { RoundTree(3), RoundTree(4), Conifer(3), Conifer(4) };
            Mesh[] bushes = { Bush(3, false), Bush(4, false), Bush(3, true), Bush(4, true) };

            for (int i = 0; i < _treeCount; i++)
            {
                if (TryFindPlace(NearestTree, FarthestTree, out Vector3 place))
                {
                    GameObject tree = Plant("Tree", trees[_random.Next(trees.Length)], place, Next(0.85f, 1.5f));
                    var trunk = tree.AddComponent<CapsuleCollider>();
                    trunk.radius = TrunkWidth / 2f;
                    trunk.height = TrunkHeight * 2f;
                    trunk.center = Vector3.up * TrunkHeight;
                }
            }

            for (int i = 0; i < _bushCount; i++)
            {
                if (TryFindPlace(NearestBush, FarthestBush, out Vector3 place))
                {
                    Plant("Bush", bushes[_random.Next(bushes.Length)], place, Next(0.7f, 1.3f));
                }
            }

            CreateHills();
        }

        private void OnDestroy()
        {
            foreach (Mesh mesh in _meshes)
            {
                Destroy(mesh);
            }
        }

        private float Next(float min, float max) => Mathf.Lerp(min, max, (float)_random.NextDouble());

        // A random free place in the ring around the plot.
        private bool TryFindPlace(float nearest, float farthest, out Vector3 place)
        {
            for (int attempt = 0; attempt < AttemptsPerPlant; attempt++)
            {
                var point = new Vector2(Next(-farthest, PlotLength + farthest), Next(-farthest, PlotLength + farthest));
                if (DistanceFromPlot(point) >= nearest
                    && !_taken.Exists(other => (other - point).sqrMagnitude < Spacing * Spacing))
                {
                    _taken.Add(point);
                    place = new Vector3(point.x, 0f, point.y);
                    return true;
                }
            }

            place = default;
            return false;
        }

        private static float DistanceFromPlot(Vector2 point)
        {
            float x = Mathf.Max(-point.x, point.x - PlotLength, 0f);
            float z = Mathf.Max(-point.y, point.y - PlotLength, 0f);
            return Mathf.Sqrt(x * x + z * z);
        }

        private GameObject Plant(string plantName, Mesh mesh, Vector3 position, float scale)
        {
            GameObject plant = CreateObject(plantName, mesh, _wood, _leavesDark, _leavesLight, _flowers);
            plant.transform.SetPositionAndRotation(position, Quaternion.Euler(0f, Next(0f, 360f), 0f));
            plant.transform.localScale = Vector3.one * scale;
            return plant;
        }

        private GameObject CreateObject(string objectName, Mesh mesh, params Material[] materials)
        {
            var created = new GameObject(objectName) { layer = gameObject.layer };
            created.transform.SetParent(transform, false);
            created.AddComponent<MeshFilter>().sharedMesh = mesh;
            created.AddComponent<MeshRenderer>().sharedMaterials = materials;
            return created;
        }

        // A trunk with one big crown and smaller blobs around it.
        private Mesh RoundTree(int blobs)
        {
            var data = new MeshData(SubmeshCount);
            AddTrunk(data);
            AddBlob(data, new Vector3(0f, 2.9f, 0f), new Vector3(1.35f, 1.25f, 1.35f), DarkSubmesh);
            for (int i = 0; i < blobs; i++)
            {
                Vector3 outward = Quaternion.Euler(0f, 360f * i / blobs + Next(-20f, 20f), 0f) * Vector3.forward;
                float radius = Next(0.65f, 0.9f);
                AddBlob(data, outward * 0.85f + Vector3.up * Next(2.6f, 3.6f), Vector3.one * radius,
                    i % 2 == 0 ? LightSubmesh : DarkSubmesh);
            }

            return Finish(data, "RoundTree");
        }

        // Flattened blobs, smaller and smaller towards the top.
        private Mesh Conifer(int layers)
        {
            var data = new MeshData(SubmeshCount);
            AddTrunk(data);
            for (int i = 0; i < layers; i++)
            {
                float radius = Mathf.Lerp(1.35f, 0.5f, (float)i / (layers - 1));
                AddBlob(data, Vector3.up * (1.6f + i * 0.85f), new Vector3(radius, 0.75f, radius),
                    i % 2 == 0 ? DarkSubmesh : LightSubmesh);
            }

            return Finish(data, "Conifer");
        }

        private Mesh Bush(int blobs, bool flowering)
        {
            var data = new MeshData(SubmeshCount);
            for (int i = 0; i < blobs; i++)
            {
                Vector3 outward = Quaternion.Euler(0f, 360f * i / blobs, 0f) * Vector3.forward;
                float radius = Next(0.4f, 0.65f);
                Vector3 center = outward * 0.4f + Vector3.up * (radius * 0.6f);
                AddBlob(data, center, Vector3.one * radius, i % 2 == 0 ? DarkSubmesh : LightSubmesh);

                for (int flower = 0; flowering && flower < FlowersPerBlob; flower++)
                {
                    // On the upper, outer part of the blob, half sunk in the leaves.
                    Vector3 direction = Quaternion.Euler(Next(-65f, 5f), Next(-65f, 65f), 0f) * Vector3.forward;
                    direction = Quaternion.LookRotation(outward) * direction;
                    BlobMesh.Append(data, center + direction * radius, Vector3.one * FlowerRadius, 5, 8, FlowerSubmesh);
                }
            }

            return Finish(data, "Bush");
        }

        private void CreateHills()
        {
            var data = new MeshData();
            AddBlob(data, Vector3.zero, Vector3.one, 0);
            Mesh hill = Finish(data, "Hill");

            var center = new Vector3(PlotLength / 2f, 0f, PlotLength / 2f);
            for (int i = 0; i < _hillCount; i++)
            {
                Vector3 outward = Quaternion.Euler(0f, 360f * i / _hillCount, 0f) * Vector3.forward;
                GameObject hillObject = CreateObject("Hill", hill, i % 2 == 0 ? _leavesDark : _leavesLight);
                hillObject.transform.position = center + outward * (PlotLength / 2f + HillDistance + Next(-6f, 10f))
                                                + Vector3.down * 2f;
                hillObject.transform.localScale = new Vector3(Next(18f, 30f), Next(9f, 17f), Next(18f, 30f));
                hillObject.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.Off;
            }
        }

        private static void AddTrunk(MeshData data)
        {
            RoundedBoxMesh.Append(data, Vector3.up * (TrunkHeight / 2f),
                new Vector3(TrunkWidth, TrunkHeight, TrunkWidth), TrunkWidth * 0.4f, WallStyle.RoundingSegments,
                WoodSubmesh);
        }

        private static void AddBlob(MeshData data, Vector3 center, Vector3 radii, int submesh)
        {
            BlobMesh.Append(data, center, radii, Rings, Segments, submesh);
        }

        private Mesh Finish(MeshData data, string meshName)
        {
            var mesh = new Mesh { name = meshName };
            data.ApplyTo(mesh);
            _meshes.Add(mesh);
            return mesh;
        }
    }
}
