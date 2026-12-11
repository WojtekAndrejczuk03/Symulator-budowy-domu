using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// A door leaf in the scene: swings between closed and open around its hinge when toggled.
    /// Created by <see cref="BuildingView"/> for every door; the open state is not part of the
    /// building data, so it is not saved and not undone.
    /// </summary>
    public class DoorLeaf : MonoBehaviour
    {
        // Degrees per second.
        private const float SwingSpeed = 240f;

        private Quaternion _closed;
        private Quaternion _open;

        public WallData Wall { get; private set; }
        public int Floor { get; private set; }
        public bool IsOpen { get; private set; }

        public void Init(WallData wall, int floor, DoorPlacement placement)
        {
            Wall = wall;
            Floor = floor;
            _closed = placement.Closed;
            _open = placement.Open;
            transform.SetPositionAndRotation(placement.Hinge, _closed);
        }

        public void Toggle()
        {
            IsOpen = !IsOpen;
        }

        private void Update()
        {
            Quaternion target = IsOpen ? _open : _closed;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, SwingSpeed * Time.deltaTime);
        }
    }
}
