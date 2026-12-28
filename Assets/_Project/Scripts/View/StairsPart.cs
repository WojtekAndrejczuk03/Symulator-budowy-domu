using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Marks the scene object of stairs, so a tool hitting its collider knows which stairs it is.
    /// Created by <see cref="BuildingView"/>.
    /// </summary>
    public class StairsPart : MonoBehaviour
    {
        public StairsData Stairs { get; private set; }
        public int Floor { get; private set; }

        public void Init(StairsData stairs, int floor)
        {
            Stairs = stairs;
            Floor = floor;
        }
    }
}
