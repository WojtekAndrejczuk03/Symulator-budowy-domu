using HouseBuilder.Model;

namespace HouseBuilder.View
{
    /// <summary>A door leaf in the scene. Created by <see cref="BuildingView"/> for every door.</summary>
    public class DoorLeaf : SwingingLeaf
    {
        public WallData Wall { get; private set; }
        public int Floor { get; private set; }

        public override string PromptName => "drzwi";

        public void Init(WallData wall, int floor, DoorPlacement placement)
        {
            Wall = wall;
            Floor = floor;
            transform.position = placement.Hinge;
            InitSwing(placement.Closed, placement.Open);
        }
    }
}
