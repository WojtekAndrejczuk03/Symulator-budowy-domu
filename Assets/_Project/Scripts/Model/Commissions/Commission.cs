using System;
using System.Collections.Generic;
using System.Linq;

namespace HouseBuilder.Model
{
    /// <summary>
    /// A house ordered by a client. Meeting all required goals gives one star,
    /// every bonus goal met on top of that gives another.
    /// </summary>
    public sealed class Commission
    {
        public const int BonusCount = 2;
        public const int MaxStars = 1 + BonusCount;

        /// <summary>Used in file names; must never change once released.</summary>
        public string Id { get; }

        public string Title { get; }
        public string Description { get; }
        public IReadOnlyList<CommissionGoal> Required { get; }
        public IReadOnlyList<CommissionGoal> Bonus { get; }

        public Commission(string id, string title, string description, CommissionGoal[] required,
            CommissionGoal[] bonus)
        {
            if (bonus.Length != BonusCount)
            {
                throw new ArgumentException($"A commission needs {BonusCount} bonus goals.", nameof(bonus));
            }

            Id = id;
            Title = title;
            Description = description;
            Required = required;
            Bonus = bonus;
        }

        /// <summary>Stars the building would get now; 0 if a required goal is not met.</summary>
        public int Stars(BuildingData building)
        {
            if (!Required.All(goal => goal.Check(building).IsMet))
            {
                return 0;
            }

            return 1 + Bonus.Count(goal => goal.Check(building).IsMet);
        }
    }
}
