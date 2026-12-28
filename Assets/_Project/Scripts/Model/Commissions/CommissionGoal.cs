using System;

namespace HouseBuilder.Model
{
    /// <summary>One thing the client wants. Checked on the building data alone.</summary>
    public sealed class CommissionGoal
    {
        private readonly Func<BuildingData, GoalProgress> _check;

        /// <summary>Text for the player, in Polish.</summary>
        public string Text { get; }

        public CommissionGoal(string text, Func<BuildingData, GoalProgress> check)
        {
            Text = text ?? throw new ArgumentNullException(nameof(text));
            _check = check ?? throw new ArgumentNullException(nameof(check));
        }

        public GoalProgress Check(BuildingData building) => _check(building);
    }
}
