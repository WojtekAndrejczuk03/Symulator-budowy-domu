using System;
using System.Collections.Generic;

namespace HouseBuilder.Model
{
    /// <summary>All commissions of the game, in the order they are unlocked.</summary>
    public static class CommissionCatalog
    {
        public static IReadOnlyList<Commission> All { get; } = new[]
        {
            new Commission("domek", "Domek na start",
                "Mały, prosty domek. Byle nie padało do środka.",
                new[] { Walls(), Entrance(1), Windows(2), Roof() },
                new[] { Gable(1), AreaAtMost(20) }),

            new Commission("ogrodek", "Dom z ogródkiem",
                "Pies lubi biegać, więc bez płotu ani rusz.",
                new[] { Walls(), Entrance(1), Windows(3), Roof(), Fence(), Gate() },
                new[] { AreaAtLeast(24), Windows(6) }),

            new Commission("narozny", "Dom z załamaniem",
                "Zwykły prostokąt? Nuda. Niech dom ma kształt L, T albo U.",
                new[] { Walls(), Entrance(1), Windows(4), Roof(), NotRectangle(), AreaAtLeast(30) },
                new[] { InteriorWalls(6), Entrance(2) }),

            new Commission("pietro", "Pokój z widokiem",
                "Rodzina się powiększa. Potrzebne piętro i wygodne schody.",
                new[] { Walls(), Entrance(1), Roof(), Stairs(), UpperArea(16), Windows(6) },
                new[] { UpperWindows(5), Gable(1) }),

            new Commission("wieza", "Mała działka",
                "Miejsca jest mało, więc budujemy w górę.",
                new[] { Walls(), Entrance(1), Roof(), Stairs(), UpperArea(10), AreaAtMost(20) },
                new[] { AreaAtMost(12), Windows(8) }),

            new Commission("rezydencja", "Rezydencja",
                "Pokaż wszystko, co umiesz. Ma być dużo i z rozmachem.",
                new[]
                {
                    Walls(), Entrance(2), Roof(), Stairs(), AreaAtLeast(60), UpperArea(30), Windows(14), Fence(), Gate()
                },
                new[] { InteriorWalls(20), Gable(2) })
        };

        /// <summary>The commission after the given one, or null after the last.</summary>
        public static Commission Next(Commission commission)
        {
            for (int i = 0; i + 1 < All.Count; i++)
            {
                if (All[i] == commission)
                {
                    return All[i + 1];
                }
            }

            return null;
        }

        private static CommissionGoal Walls() =>
            new CommissionGoal("Ściany dookoła każdej kondygnacji", HouseMeasures.OuterWalls);

        private static CommissionGoal Roof() =>
            new CommissionGoal("Dach nad całym domem", HouseMeasures.RoofedArea);

        private static CommissionGoal Entrance(int count) =>
            AtLeast(count == 1 ? "Drzwi wejściowe" : "Wejścia do domu", HouseMeasures.Entrances, count);

        private static CommissionGoal Windows(int count) =>
            AtLeast("Okna", building => HouseMeasures.Modules(building, WallModule.Window), count);

        private static CommissionGoal UpperWindows(int count) =>
            AtLeast("Okna na piętrze", HouseMeasures.UpperWindows, count);

        private static CommissionGoal InteriorWalls(int count) =>
            AtLeast("Ściany wewnętrzne", HouseMeasures.InteriorWalls, count);

        private static CommissionGoal Gable(int count) =>
            AtLeast(count == 1 ? "Dach dwuspadowy" : "Dachy dwuspadowe", HouseMeasures.GableRoofs, count);

        private static CommissionGoal Stairs() => AtLeast("Schody na piętro", HouseMeasures.Stairs, 1);

        private static CommissionGoal Fence() => AtLeast("Płot dookoła domu", HouseMeasures.IsFenced, 1);

        private static CommissionGoal Gate() => AtLeast("Furtka", HouseMeasures.Gates, 1);

        private static CommissionGoal NotRectangle() =>
            AtLeast("Kształt inny niż prostokąt", HouseMeasures.IsNotRectangle, 1);

        private static CommissionGoal AreaAtLeast(int cells) =>
            AtLeast($"Parter: co najmniej {cells} m²", HouseMeasures.GroundArea, cells);

        private static CommissionGoal UpperArea(int cells) =>
            AtLeast($"Piętro: co najmniej {cells} m²", HouseMeasures.UpperArea, cells);

        private static CommissionGoal AreaAtMost(int cells) => new CommissionGoal($"Parter: najwyżej {cells} m²",
            building => GoalProgress.AtMost(HouseMeasures.GroundArea(building), cells));

        private static CommissionGoal AtLeast(string text, Func<BuildingData, int> measure, int count) =>
            new CommissionGoal(text, building => GoalProgress.AtLeast(measure(building), count));
    }
}
