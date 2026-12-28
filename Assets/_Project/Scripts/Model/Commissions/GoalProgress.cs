namespace HouseBuilder.Model
{
    /// <summary>How far a goal of a commission is: a measured value and the range it has to be in.</summary>
    public readonly struct GoalProgress
    {
        public int Current { get; }
        public int Limit { get; }

        /// <summary>True if the value must not exceed the limit, false if it has to reach it.</summary>
        public bool IsUpperLimit { get; }

        /// <summary>An upper limit also needs a value above zero: an empty plot is not a small house.</summary>
        public bool IsMet => IsUpperLimit ? Current > 0 && Current <= Limit : Current >= Limit;

        private GoalProgress(int current, int limit, bool isUpperLimit)
        {
            Current = current;
            Limit = limit;
            IsUpperLimit = isUpperLimit;
        }

        public static GoalProgress AtLeast(int current, int limit) => new GoalProgress(current, limit, false);

        public static GoalProgress AtMost(int current, int limit) => new GoalProgress(current, limit, true);
    }
}
