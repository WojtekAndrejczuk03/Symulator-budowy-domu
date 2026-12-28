using System.Collections.Generic;
using HouseBuilder.Building;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Shows the fence from the building data: one object per module, sharing a few meshes.
    /// Modules that did not change keep their objects, so an open gate stays open.
    /// </summary>
    public class FenceView : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private Material _fenceMaterial;
        [SerializeField] private Material _gateMaterial;

        private readonly Dictionary<FenceData, GameObject> _parts = new Dictionary<FenceData, GameObject>();
        private BuildingData _building;
        private Mesh _panel;
        private Mesh _gatePosts;
        private Mesh _gateLeaf;

        // Start, not Awake: the controller creates the building data in its Awake.
        private void Start()
        {
            _panel = new Mesh { name = "FencePanel" };
            FenceMesh.BuildPanel(_panel);
            _gatePosts = new Mesh { name = "GatePosts" };
            FenceMesh.BuildGatePosts(_gatePosts);
            _gateLeaf = new Mesh { name = "GateLeaf" };
            FenceMesh.BuildGateLeaf(_gateLeaf);

            _building = _controller.Building;
            _building.BuildingChanged += OnBuildingChanged;
            OnBuildingChanged(0);
        }

        private void OnDestroy()
        {
            if (_building != null)
            {
                _building.BuildingChanged -= OnBuildingChanged;
            }

            Destroy(_panel);
            Destroy(_gatePosts);
            Destroy(_gateLeaf);
        }

        private void OnBuildingChanged(int level)
        {
            if (level != 0)
            {
                return;
            }

            foreach (FenceData fence in new List<FenceData>(_parts.Keys))
            {
                if (!_building.TryGetFence(fence.Edge, out FenceData current) || current != fence)
                {
                    // Destroy works at the end of the frame; switching off removes the colliders at once.
                    _parts[fence].SetActive(false);
                    Destroy(_parts[fence]);
                    _parts.Remove(fence);
                }
            }

            foreach (FenceData fence in _building.Fences)
            {
                if (!_parts.ContainsKey(fence))
                {
                    _parts.Add(fence, Create(fence));
                }
            }
        }

        private GameObject Create(FenceData fence)
        {
            bool isGate = fence.Kind == FenceKind.Gate;
            GameObject module = CreateObject(fence.ToString(), transform, isGate ? _gatePosts : _panel, _fenceMaterial);
            module.transform.SetPositionAndRotation(GridMath.EdgeCenter(fence.Edge, 0f),
                GridMath.EdgeRotation(fence.Edge));
            module.AddComponent<FencePart>().Init(fence);

            if (!isGate)
            {
                AddCollider(module, 0f, GridSettings.CellSize);
                return module;
            }

            AddCollider(module, -GridSettings.CellSize / 2f, FenceMesh.PostWidth);
            AddCollider(module, GridSettings.CellSize / 2f, FenceMesh.PostWidth);

            GameObject leaf = CreateObject("GateLeaf", module.transform, _gateLeaf, _gateMaterial);
            leaf.transform.localPosition = Vector3.right * FenceMesh.HingeOffset;
            AddCollider(leaf, FenceMesh.LeafWidth / 2f, FenceMesh.LeafWidth);
            leaf.AddComponent<GateLeaf>().Init();
            return module;
        }

        private static GameObject CreateObject(string objectName, Transform parent, Mesh mesh, Material material)
        {
            var created = new GameObject(objectName);
            created.transform.SetParent(parent, false);
            created.AddComponent<MeshFilter>().sharedMesh = mesh;
            created.AddComponent<MeshRenderer>().sharedMaterial = material;
            return created;
        }

        private static void AddCollider(GameObject target, float x, float width)
        {
            var box = target.AddComponent<BoxCollider>();
            box.center = new Vector3(x, FenceMesh.PostHeight / 2f, 0f);
            box.size = new Vector3(width, FenceMesh.PostHeight, FenceMesh.PostWidth);
        }
    }
}
