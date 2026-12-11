using HouseBuilder.Building;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Shows the building data in the scene. Listens to <see cref="BuildingData.BuildingChanged"/>
    /// and rebuilds only the storey that changed: its slab and its walls.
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
                SlabMeshBuilder.Build(parts.Slab.Mesh, floor.Cells);
                RefreshCollider(parts.Slab);
            }

            if (Show(parts.Walls, floor.Walls.Count > 0))
            {
                WallMeshBuilder.Build(parts.Walls.Mesh, floor.Walls);
                RefreshCollider(parts.Walls);
            }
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
