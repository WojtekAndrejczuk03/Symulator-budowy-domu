using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Marks the scene object of a roof, so a tool hitting its collider knows which roof it is.
    /// Created by <see cref="BuildingView"/>; owns its meshes.
    /// </summary>
    public class RoofPart : MonoBehaviour
    {
        private Mesh[] _meshes;

        public RoofData Roof { get; private set; }
        public int Floor { get; private set; }

        public void Init(RoofData roof, int floor, params Mesh[] meshes)
        {
            Roof = roof;
            Floor = floor;
            _meshes = meshes;
        }

        private void OnDestroy()
        {
            foreach (Mesh mesh in _meshes)
            {
                Destroy(mesh);
            }
        }
    }
}
