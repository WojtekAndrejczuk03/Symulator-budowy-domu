namespace HouseBuilder.Building
{
    /// <summary>
    /// A build tool (foundation, wall, eraser...). Tools are components switched on and off
    /// by <see cref="BuildToolController"/>: only the active tool is enabled, and only in
    /// build mode. A tool must cancel any unfinished operation when it gets disabled.
    /// </summary>
    public interface IBuildTool
    {
        /// <summary>Name shown in the HUD.</summary>
        string DisplayName { get; }

        /// <summary>
        /// Current choice of the tool with the keys that change it, e.g. the type of a roof, or what to do
        /// next. Shown above the tool bar.
        /// </summary>
        string Hint { get; }

        /// <summary>True while an operation is started but not finished; Esc then cancels it.</summary>
        bool IsDrawing => false;
    }
}
