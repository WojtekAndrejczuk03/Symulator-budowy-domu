using System.Collections.Generic;
using HouseBuilder.Model;
using UnityEngine;

namespace HouseBuilder.Save
{
    /// <summary>Best result of every commission. The next one unlocks after getting any star.</summary>
    public sealed class CommissionProgress
    {
        private readonly Dictionary<string, int> _stars = new Dictionary<string, int>();

        public IReadOnlyDictionary<string, int> Stars => _stars;

        public int GetStars(Commission commission) => _stars.TryGetValue(commission.Id, out int stars) ? stars : 0;

        /// <summary>Remembers a result; a worse one than before changes nothing.</summary>
        public void Record(string commissionId, int stars)
        {
            stars = Mathf.Clamp(stars, 0, Commission.MaxStars);
            if (!_stars.TryGetValue(commissionId, out int best) || stars > best)
            {
                _stars[commissionId] = stars;
            }
        }

        public bool IsUnlocked(IReadOnlyList<Commission> commissions, int index) =>
            index == 0 || GetStars(commissions[index - 1]) > 0;
    }
}
