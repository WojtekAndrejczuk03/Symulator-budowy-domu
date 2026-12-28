namespace HouseBuilder.Model
{
    /// <summary>How many visual variants each wall module has (chosen with Q / E).</summary>
    public static class WallModuleVariants
    {
        /// <summary>Window: 0 = four panes with bars, 1 = one large pane, 2 = tall with a low sill, 3 = small and high up.</summary>
        public const int WindowCount = 4;

        /// <summary>Door: 0 = solid wood, 1 = wood with a glass pane, 2 = glazed from top to bottom, 3 = small window.</summary>
        public const int DoorCount = 4;

        public static int Count(WallModule module)
        {
            switch (module)
            {
                case WallModule.Window: return WindowCount;
                case WallModule.Door: return DoorCount;
                default: return 1;
            }
        }

        /// <summary>Variant <paramref name="step"/> places further, wrapping around.</summary>
        public static int Cycle(WallModule module, int variant, int step)
        {
            int count = Count(module);
            return ((variant + step) % count + count) % count;
        }
    }
}
