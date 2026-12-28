using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Marks the scene object of a roof, so a tool hitting its collider knows which roof it is.
    /// Created by <see cref="BuildingView"/>; owns its mesh.
    /// </summary>
    public class RoofPart : MonoBehaviour
    {
        private Mesh _mesh;

        public RoofData Roof { get; private set; }
        public int Floor { get; private set; }

        public void Init(RoofData roof, int floor, Mesh mesh)
        {
            Roof = roof;
            Floor = floor;
            _mesh = mesh;
        }

        private void OnDestroy()
        {
            Destroy(_mesh);
        }
    }
}
