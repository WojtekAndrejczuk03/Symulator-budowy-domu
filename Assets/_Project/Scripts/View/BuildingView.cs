using System.Collections.Generic;
using HouseBuilder.Building;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Shows the building data in the scene. Listens to <see cref="BuildingData.BuildingChanged"/>
    /// and rebuilds only the storey that changed: its slab, walls, door leaves, stairs and roofs,
    /// plus what depends on it: the slab above (it has an opening over the stairs) and the roofs below
    /// (they cover only what the changed storey does not).
    /// </summary>
    public class BuildingView : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private Material _slabMaterial;
        [SerializeField] private Material _upperSlabMaterial;

        // Order = WallFinish.
        [SerializeField] private Material[] _wallMaterials;
        [SerializeField] private Material _frameMaterial;
        [SerializeField] private Material _glassMaterial;
        [SerializeField] private Material _woodMaterial;
        [SerializeField] private Material _leavesMaterial;
        [SerializeField] private Material _flowerMaterial;

        // Order = RoofData.Color.
        [SerializeField] private Material[] _roofMaterials;
        [SerializeField] private Material[] _roofTileMaterials;

        // For every color its RoofTilesMesh.ShadeCount shades, in the order of the submeshes.
        [SerializeField] private Material[] _roofShadeMaterials;

        private BuildingData _building;
        private FloorParts[] _floors;

        // One leaf mesh per door variant, shared by all doors.
        private readonly Dictionary<int, Mesh> _leafMeshes = new Dictionary<int, Mesh>();

        // Shared by all stairs.
        private Mesh _stairsMesh;
        private Mesh _stairsColliderMesh;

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
            public readonly Dictionary<StairsData, StairsPart> Stairs = new Dictionary<StairsData, StairsPart>();
            public readonly List<RoofPart> Roofs = new List<RoofPart>();
        }

        // Start, not Awake: the controller creates the building data in its Awake.
        private void Start()
        {
            _building = _controller.Building;
            _floors = new FloorParts[_building.Floors.Count];

            _stairsMesh = new Mesh { name = "Stairs" };
            StairsMesh.Build(_stairsMesh);
            _stairsColliderMesh = new Mesh { name = "StairsCollider" };
            StairsMesh.BuildCollider(_stairsColliderMesh);

            for (int level = 0; level < _floors.Length; level++)
            {
                float floorSurface = GridMath.FloorElevation(level);
                _floors[level] = new FloorParts
                {
                    // The slab's top is the floor surface of the storey.
                    Slab = CreatePart($"Floor{level}_Slab", floorSurface - GridSettings.SlabThickness,
                        new[] { level == 0 ? _slabMaterial : _upperSlabMaterial }),
                    Walls = CreatePart($"Floor{level}_Walls", floorSurface, WallMaterials())
                };
            }

            for (int level = 0; level < _floors.Length; level++)
            {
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

            Destroy(_stairsMesh);
            Destroy(_stairsColliderMesh);

            foreach (Mesh mesh in _leafMeshes.Values)
            {
                Destroy(mesh);
            }
        }

        // Order matches the submeshes of WallMeshBuilder.
        private Material[] WallMaterials()
        {
            var materials = new Material[WallMeshBuilder.SubmeshCount];
            for (int i = 0; i < WallFinishes.Count; i++)
            {
                materials[WallMeshBuilder.FinishSubmesh((WallFinish)i)] = _wallMaterials[i];
            }

            materials[WallMeshBuilder.FrameSubmesh] = _frameMaterial;
            materials[WallMeshBuilder.GlassSubmesh] = _glassMaterial;
            materials[WallMeshBuilder.WoodSubmesh] = _woodMaterial;
            materials[WallMeshBuilder.LeavesSubmesh] = _leavesMaterial;
            materials[WallMeshBuilder.FlowerSubmesh] = _flowerMaterial;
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

            RebuildSlab(level);
            if (level + 1 < _floors.Length)
            {
                RebuildSlab(level + 1);
            }

            if (Show(parts.Walls, floor.Walls.Count > 0))
            {
                WallMeshBuilder.Build(parts.Walls.Mesh, floor.Walls, floor);
                RefreshCollider(parts.Walls);
            }

            SyncDoors(floor, parts);
            SyncStairs(floor, parts);

            RebuildRoofs(level);
            if (level > 0)
            {
                RebuildRoofs(level - 1);
            }
        }

        private void RebuildRoofs(int level)
        {
            List<RoofPart> parts = _floors[level].Roofs;
            foreach (RoofPart part in parts)
            {
                Remove(part.gameObject);
            }

            parts.Clear();
            foreach (ResolvedRoof roof in ResolvedRoof.ForStorey(_building, level))
            {
                parts.Add(CreateRoof(roof, level));
            }
        }

        private RoofPart CreateRoof(ResolvedRoof roof, int level)
        {
            var roofObject = new GameObject(roof.Data.ToString());
            roofObject.transform.SetParent(transform, false);
            roofObject.transform.localPosition = Vector3.up * RoofMeshBuilder.BaseElevation(level);

            var mesh = new Mesh { name = "Roof" };
            RoofMeshBuilder.Build(mesh, _building, level, roof, detailed: true);
            var colliderMesh = new Mesh { name = "RoofCollider" };
            RoofMeshBuilder.Build(colliderMesh, _building, level, roof, detailed: false);

            var materials = new Material[RoofMeshBuilder.SubmeshCount];
            materials[RoofMeshBuilder.TileSubmesh] = _roofTileMaterials[roof.Data.Color % _roofTileMaterials.Length];
            materials[RoofMeshBuilder.TrimSubmesh] = _roofMaterials[roof.Data.Color % _roofMaterials.Length];
            materials[RoofMeshBuilder.WallSubmesh] =
                _wallMaterials[(int)WallFinishes.Dominant(_building.GetFloor(level))];

            materials[RoofMeshBuilder.CeilingSubmesh] = _wallMaterials[(int)WallFinish.Cream];
            materials[RoofMeshBuilder.ChimneySubmesh] = _wallMaterials[(int)WallFinish.Brick];
            for (int i = 0; i < RoofTilesMesh.ShadeCount; i++)
            {
                materials[RoofMeshBuilder.FirstShadeSubmesh + i] =
                    _roofShadeMaterials[(roof.Data.Color * RoofTilesMesh.ShadeCount + i) % _roofShadeMaterials.Length];
            }

            roofObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            roofObject.AddComponent<MeshRenderer>().sharedMaterials = materials;
            roofObject.AddComponent<MeshCollider>().sharedMesh = colliderMesh;

            var part = roofObject.AddComponent<RoofPart>();
            part.Init(roof.Data, level, mesh, colliderMesh);
            return part;
        }

        private void RebuildSlab(int level)
        {
            MeshPart slab = _floors[level].Slab;
            HashSet<Vector2Int> cells = StairsRules.SlabCells(_building, level);
            if (Show(slab, cells.Count > 0))
            {
                SlabMeshBuilder.Build(slab.Mesh, cells, withBottom: level > 0);
                RefreshCollider(slab);
            }
        }

        private void SyncStairs(FloorData floor, FloorParts parts)
        {
            var current = new HashSet<StairsData>(floor.Stairs);
            foreach (StairsData stairs in new List<StairsData>(parts.Stairs.Keys))
            {
                if (!current.Contains(stairs))
                {
                    Remove(parts.Stairs[stairs].gameObject);
                    parts.Stairs.Remove(stairs);
                }
            }

            foreach (StairsData stairs in floor.Stairs)
            {
                if (!parts.Stairs.ContainsKey(stairs))
                {
                    parts.Stairs.Add(stairs, CreateStairs(stairs, floor.Level));
                }
            }
        }

        private StairsPart CreateStairs(StairsData stairs, int level)
        {
            var stairsObject = new GameObject(stairs.ToString());
            stairsObject.transform.SetParent(transform, false);
            stairsObject.transform.SetPositionAndRotation(StairsMesh.Position(stairs, level),
                StairsMesh.Rotation(stairs));

            stairsObject.AddComponent<MeshFilter>().sharedMesh = _stairsMesh;
            stairsObject.AddComponent<MeshRenderer>().sharedMaterial = _woodMaterial;

            var collider = stairsObject.AddComponent<MeshCollider>();
            collider.convex = true;
            collider.sharedMesh = _stairsColliderMesh;

            var part = stairsObject.AddComponent<StairsPart>();
            part.Init(stairs, level);
            return part;
        }

        // Destroy works at the end of the frame; switching off removes the collider at once.
        private static void Remove(GameObject part)
        {
            part.SetActive(false);
            Destroy(part);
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
