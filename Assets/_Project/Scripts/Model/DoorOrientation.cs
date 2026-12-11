namespace HouseBuilder.Model
{
    /// <summary>
    /// Decodes <see cref="WallData.Orientation"/> of a door: which side of the opening the hinges are on
    /// and to which side of the wall the leaf swings. R cycles through the four combinations.
    /// </summary>
    public static class DoorOrientation
    {
        /// <summary>Number of distinct orientations.</summary>
        public const int Count = 4;

        /// <summary>
        /// True if the hinges are at the end of the opening with the higher X / Z coordinate,
        /// false if at the lower one.
        /// </summary>
        public static bool HingeAtUpperEnd(int orientation) => (orientation & 1) != 0;

        /// <summary>
        /// True if the leaf swings towards <see cref="EdgeId.OtherCell"/> (+Z for a North edge,
        /// +X for an East edge), false if towards <see cref="EdgeId.Cell"/>.
        /// </summary>
        public static bool OpensTowardsOtherCell(int orientation) => (orientation & 2) != 0;

        /// <summary>The next orientation in the R cycle.</summary>
        public static int Next(int orientation) => (orientation + 1) % Count;
    }
}
