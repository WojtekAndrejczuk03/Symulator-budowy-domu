using HouseBuilder.Model;

namespace HouseBuilder.Save
{
    /// <summary>What the player chose in the menu, passed on to the building scene.</summary>
    public static class GameSession
    {
        /// <summary>The commission being built, or null when building freely.</summary>
        public static Commission Commission { get; private set; }

        /// <summary>True if the scene starts with the saved house. Read once by the save controller.</summary>
        public static bool LoadOnStart { get; set; }

        public static SaveService SaveService =>
            Commission == null ? SaveService.Default : SaveService.For(Commission);

        public static void StartFree(bool loadSave)
        {
            Commission = null;
            LoadOnStart = loadSave;
        }

        /// <summary>A commission started before goes on from its saved house.</summary>
        public static void StartCommission(Commission commission)
        {
            Commission = commission;
            LoadOnStart = SaveService.Exists;
        }
    }
}
