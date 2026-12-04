using HouseBuilder.Building;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Shows the building data in the scene. Listens to <see cref="BuildingData.BuildingChanged"/>
    /// and rebuilds only the storey that changed. For now: the slab of each storey.
    /// </summary>
    public class BuildingView : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private Material _slabMaterial;

        private BuildingData _building;
        private FloorSlab[] _slabs;

        private sealed class FloorSlab
        {
            public GameObject GameObject;
            public Mesh Mesh;
            public MeshCollider Collider;
        }

        // Start, not Awake: the controller creates the building data in its Awake.
        private void Start()
        {
            _building = _controller.Building;
            _slabs = new FloorSlab[_building.Floors.Count];

            for (int level = 0; level < _slabs.Length; level++)
            {
                _slabs[level] = CreateSlab(level);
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

            if (_slabs == null)
            {
                return;
            }

            foreach (FloorSlab slab in _slabs)
            {
                Destroy(slab.Mesh);
            }
        }

        private FloorSlab CreateSlab(int level)
        {
            var slabObject = new GameObject($"Floor{level}_Slab");
            slabObject.transform.SetParent(transform, false);

            // The slab's top is the floor surface of the storey.
            slabObject.transform.localPosition =
                new Vector3(0f, GridMath.FloorElevation(level) - GridSettings.SlabThickness, 0f);

            var mesh = new Mesh { name = $"Floor{level}_Slab" };
            slabObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            slabObject.AddComponent<MeshRenderer>().sharedMaterial = _slabMaterial;

            return new FloorSlab
            {
                GameObject = slabObject,
                Mesh = mesh,
                Collider = slabObject.AddComponent<MeshCollider>()
            };
        }

        private void Rebuild(int level)
        {
            FloorData floor = _building.GetFloor(level);
            FloorSlab slab = _slabs[level];

            bool hasCells = floor.Cells.Count > 0;
            slab.GameObject.SetActive(hasCells);
            if (!hasCells)
            {
                return;
            }

            SlabMeshBuilder.Build(slab.Mesh, floor.Cells);

            // Re-assigning makes the collider pick up the changed mesh.
            slab.Collider.sharedMesh = null;
            slab.Collider.sharedMesh = slab.Mesh;
        }
    }
}
