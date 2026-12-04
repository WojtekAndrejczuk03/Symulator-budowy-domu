using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Draws foundation guide lines as thin flat strips on the floor of a storey.
    /// Lines that a side of the drawn rectangle lies on use the "aligned" material.
    /// </summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public class GuideLinesView : MonoBehaviour
    {
        [SerializeField] private Material _lineMaterial;
        [SerializeField] private Material _alignedMaterial;
        [SerializeField] private float _lineWidth = 0.04f;

        // Lines reach this many cells beyond the footprint and the rectangle.
        [SerializeField] private int _margin = 3;

        // Above the grid lines and the cell highlight, below the rectangle preview.
        private const float HeightOffset = 0.025f;

        private readonly List<Vector3> _vertices = new List<Vector3>();
        private readonly List<int> _normalLines = new List<int>();
        private readonly List<int> _alignedLines = new List<int>();

        private Mesh _mesh;
        private MeshRenderer _renderer;

        private void Awake()
        {
            _mesh = new Mesh { name = "GuideLines" };
            _mesh.subMeshCount = 2;
            GetComponent<MeshFilter>().sharedMesh = _mesh;

            _renderer = GetComponent<MeshRenderer>();
            _renderer.sharedMaterials = new[] { _lineMaterial, _alignedMaterial };
            _renderer.enabled = false;
        }

        private void OnDestroy()
        {
            Destroy(_mesh);
        }

        public void Hide()
        {
            // May be called by the tool before this component's Awake ran.
            if (_renderer != null)
            {
                _renderer.enabled = false;
            }
        }

        /// <summary>Shows the guides of a footprint around the rectangle being drawn.</summary>
        public void Show(GuideLines guides, CellRect footprintBounds, CellRect rect, int floor)
        {
            if (guides.IsEmpty)
            {
                Hide();
                return;
            }

            // Area the lines span: footprint and rectangle together, plus a margin, kept on the plot.
            int minX = Mathf.Max(0, Mathf.Min(footprintBounds.Min.x, rect.Min.x) - _margin);
            int minZ = Mathf.Max(0, Mathf.Min(footprintBounds.Min.y, rect.Min.y) - _margin);
            int maxX = Mathf.Min(GridSettings.PlotSize, Mathf.Max(footprintBounds.Max.x, rect.Max.x) + 1 + _margin);
            int maxZ = Mathf.Min(GridSettings.PlotSize, Mathf.Max(footprintBounds.Max.y, rect.Max.y) + 1 + _margin);

            _vertices.Clear();
            _normalLines.Clear();
            _alignedLines.Clear();

            float height = GridMath.FloorElevation(floor) + HeightOffset;
            float size = GridSettings.CellSize;

            foreach (int x in guides.XLines)
            {
                bool aligned = x == rect.Min.x || x == rect.Max.x + 1;
                AddStrip(new Vector3(x * size, height, minZ * size), new Vector3(x * size, height, maxZ * size),
                    aligned ? _alignedLines : _normalLines);
            }

            foreach (int z in guides.ZLines)
            {
                bool aligned = z == rect.Min.y || z == rect.Max.y + 1;
                AddStrip(new Vector3(minX * size, height, z * size), new Vector3(maxX * size, height, z * size),
                    aligned ? _alignedLines : _normalLines);
            }

            _mesh.Clear();
            _mesh.subMeshCount = 2;
            _mesh.SetVertices(_vertices);
            _mesh.SetTriangles(_normalLines, 0);
            _mesh.SetTriangles(_alignedLines, 1);
            _mesh.RecalculateNormals();
            _mesh.RecalculateBounds();
            _renderer.enabled = true;
        }

        // Flat quad from one point to another, facing up.
        private void AddStrip(Vector3 from, Vector3 to, List<int> triangles)
        {
            Vector3 direction = (to - from).normalized;
            Vector3 side = Vector3.Cross(Vector3.up, direction) * (_lineWidth / 2f);

            int start = _vertices.Count;
            _vertices.Add(from - side);
            _vertices.Add(to - side);
            _vertices.Add(to + side);
            _vertices.Add(from + side);

            triangles.Add(start);
            triangles.Add(start + 1);
            triangles.Add(start + 2);
            triangles.Add(start);
            triangles.Add(start + 2);
            triangles.Add(start + 3);
        }
    }
}
