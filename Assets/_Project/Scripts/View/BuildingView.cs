using System.Collections.Generic;
using HouseBuilder.Building;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Shows the building data in the scene. Listens to <see cref="BuildingData.BuildingChanged"/>
    /// and rebuilds only the storey that changed: its slab, its walls and its door leaves.
    /// </summary>
    public class BuildingView : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private Material _slabMaterial;
        [SerializeField] private Material _wallMaterial;
        [SerializeField] private Material _frameMaterial;
        [SerializeField] private Material _glassMaterial;
        [SerializeField] private Material _woodMaterial;

        private BuildingData _building;
        private FloorParts[] _floors;

        // One leaf mesh per door variant, shared by all doors.
        private readonly Dictionary<int, Mesh> _leafMeshes = new Dictionary<int, Mesh>();

        // One mesh object with a collider, shown only when it has geometry.
        private sealed class MeshPart
        {
            public GameObject GameObject;
            public Mesh Mesh;
            public MeshCollider Collider;
        }

        private sealed class FloorParts
        {
            public MeshPart Slab;
            public MeshPart Walls;
            public readonly Dictionary<EdgeId, DoorLeaf> Doors = new Dictionary<EdgeId, DoorLeaf>();
        }

        // Start, not Awake: the controller creates the building data in its Awake.
        private void Start()
        {
            _building = _controller.Building;
            _floors = new FloorParts[_building.Floors.Count];

            for (int level = 0; level < _floors.Length; level++)
            {
                float floorSurface = GridMath.FloorElevation(level);
                _floors[level] = new FloorParts
                {
                    // The slab's top is the floor surface of the storey.
                    Slab = CreatePart($"Floor{level}_Slab", floorSurface - GridSettings.SlabThickness,
                        new[] { _slabMaterial }),
                    Walls = CreatePart($"Floor{level}_Walls", floorSurface, WallMaterials())
                };
                Rebuild(level);
            }

            _building.BuildingChanged += Rebuild;
        }

        private void OnDestroy()
        {
            if (_building != null)
            {
                _building.BuildingChanged -= Rebuild;
            }

            if (_floors == null)
            {
                return;
            }

            foreach (FloorParts floor in _floors)
            {
                Destroy(floor.Slab.Mesh);
                Destroy(floor.Walls.Mesh);
            }

            foreach (Mesh mesh in _leafMeshes.Values)
            {
                Destroy(mesh);
            }
        }

        // Order matches the submeshes of WallMeshBuilder.
        private Material[] WallMaterials()
        {
            var materials = new Material[WallMeshBuilder.SubmeshCount];
            materials[WallMeshBuilder.WallSubmesh] = _wallMaterial;
            materials[WallMeshBuilder.FrameSubmesh] = _frameMaterial;
            materials[WallMeshBuilder.GlassSubmesh] = _glassMaterial;
            materials[WallMeshBuilder.WoodSubmesh] = _woodMaterial;
            return materials;
        }

        private MeshPart CreatePart(string name, float height, Material[] materials)
        {
            var partObject = new GameObject(name);
            partObject.transform.SetParent(transform, false);
            partObject.transform.localPosition = new Vector3(0f, height, 0f);

            var mesh = new Mesh { name = name };
            partObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            partObject.AddComponent<MeshRenderer>().sharedMaterials = materials;

            return new MeshPart
            {
                GameObject = partObject,
                Mesh = mesh,
                Collider = partObject.AddComponent<MeshCollider>()
            };
        }

        private void Rebuild(int level)
        {
            FloorData floor = _building.GetFloor(level);
            FloorParts parts = _floors[level];

            if (Show(parts.Slab, floor.Cells.Count > 0))
            {
                SlabMeshBuilder.Build(parts.Slab.Mesh, floor.Cells, withBottom: level > 0);
                RefreshCollider(parts.Slab);
            }

            if (Show(parts.Walls, floor.Walls.Count > 0))
            {
                WallMeshBuilder.Build(parts.Walls.Mesh, floor.Walls);
                RefreshCollider(parts.Walls);
            }

            SyncDoors(floor, parts);
        }

        // Keeps one leaf per door. A door that did not change keeps its leaf, and so stays open or closed.
        private void SyncDoors(FloorData floor, FloorParts parts)
        {
            var stale = new List<EdgeId>();
            foreach (KeyValuePair<EdgeId, DoorLeaf> pair in parts.Doors)
            {
                if (!floor.TryGetWall(pair.Key, out WallData wall) || wall != pair.Value.Wall)
                {
                    stale.Add(pair.Key);
                }
            }

            foreach (EdgeId edge in stale)
            {
                Destroy(parts.Doors[edge].gameObject);
                parts.Doors.Remove(edge);
            }

            foreach (WallData wall in floor.Walls)
            {
                if (wall.Module == WallModule.Door && !parts.Doors.ContainsKey(wall.Edge))
                {
                    parts.Doors.Add(wall.Edge, CreateDoor(wall, floor.Level));
                }
            }
        }

        private DoorLeaf CreateDoor(WallData wall, int level)
        {
            var doorObject = new GameObject($"Door {wall.Edge}");
            doorObject.transform.SetParent(transform, false);

            Mesh mesh = LeafMesh(wall.Variant);
            doorObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            doorObject.AddComponent<MeshRenderer>().sharedMaterials = WallMaterials();

            var collider = doorObject.AddComponent<BoxCollider>();
            collider.center = new Vector3(DoorLeafMesh.Width / 2f, DoorLeafMesh.Height / 2f, 0f);
            collider.size = new Vector3(DoorLeafMesh.Width, DoorLeafMesh.Height, WallStyle.LeafThickness);

            var leaf = doorObject.AddComponent<DoorLeaf>();
            leaf.Init(wall, level, DoorPlacement.For(wall, GridMath.FloorElevation(level)));
            return leaf;
        }

        private Mesh LeafMesh(int variant)
        {
            if (!_leafMeshes.TryGetValue(variant, out Mesh mesh))
            {
                mesh = new Mesh { name = $"DoorLeaf{variant}" };
                DoorLeafMesh.Build(mesh, variant);
                _leafMeshes.Add(variant, mesh);
            }

            return mesh;
        }

        private static bool Show(MeshPart part, bool visible)
        {
            part.GameObject.SetActive(visible);
            return visible;
        }

        // Re-assigning makes the collider pick up the changed mesh.
        private static void RefreshCollider(MeshPart part)
        {
            part.Collider.sharedMesh = null;
            part.Collider.sharedMesh = part.Mesh;
        }
    }
}
