using System.Collections.Generic;
using System.IO;
using System.Linq;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using HouseBuilder.Save;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class CommissionTests
    {
        private BuildingData _building;
        private CommandStack _stack;

        [SetUp]
        public void SetUp()
        {
            _building = new BuildingData();
            _stack = new CommandStack(_building);
        }

        private static Vector2Int V(int x, int y) => new Vector2Int(x, y);

        private static Commission Get(string id) => CommissionCatalog.All.Single(commission => commission.Id == id);

        private void Cells(int level, int x1, int y1, int x2, int y2) =>
            _stack.Execute(EditFootprintCommand.Add(level, CellRect.FromCorners(V(x1, y1), V(x2, y2)).Cells()));

        // Walls on the whole outline: the given number of doors, then windows, then plain walls.
        private void Outline(int level, int doors, int windows)
        {
            List<OutlineEdge> edges = OutlineService.GetOutlineEdges(_building.GetFloor(level).Cells).ToList();
            for (int i = 0; i < edges.Count; i++)
            {
                WallModule module = i < doors ? WallModule.Door
                    : i < doors + windows ? WallModule.Window : WallModule.Solid;
                _stack.Execute(new PlaceWallCommand(level, new WallData(edges[i].Edge, module)));
            }
        }

        private void Line(int level, int x1, int y1, int x2, int y2) =>
            _stack.Execute(new PlaceWallsCommand(level, WallLine.Between(V(x1, y1), V(x2, y2)).Edges()));

        private void Roof(int level, int x, int y, RoofKind kind) =>
            _stack.Execute(new PlaceRoofCommand(level, new RoofData(V(x, y), kind)));

        private void Fence(int x1, int y1, int x2, int y2)
        {
            Vector2Int[] corners = { V(x1, y1), V(x2, y1), V(x2, y2), V(x1, y2) };
            for (int i = 0; i < corners.Length; i++)
            {
                IEnumerable<EdgeId> side = WallLine.Between(corners[i], corners[(i + 1) % corners.Length]).Edges();
                _stack.Execute(new PlaceFencesCommand(side, FenceKind.Panel));
            }

            _stack.Execute(new PlaceFencesCommand(WallLine.Between(corners[0], corners[0] + Vector2Int.right).Edges(),
                FenceKind.Gate));
        }

        [Test]
        public void EmptyPlot_GetsNoStars_InAnyCommission()
        {
            foreach (Commission commission in CommissionCatalog.All)
            {
                Assert.AreEqual(0, commission.Stars(_building), commission.Id);
            }
        }

        [Test]
        public void Ids_AreUnique()
        {
            CollectionAssert.AllItemsAreUnique(CommissionCatalog.All.Select(commission => commission.Id));
        }

        [Test]
        public void Domek_ThreeStars_AndLosesThemWithTheRoofOrAWall()
        {
            Cells(0, 5, 5, 8, 8);
            Outline(0, 1, 2);
            Assert.AreEqual(0, Get("domek").Stars(_building), "no roof");

            Roof(0, 5, 5, RoofKind.Flat);
            Assert.AreEqual(2, Get("domek").Stars(_building));
            Roof(0, 5, 5, RoofKind.Gable);
            Assert.AreEqual(3, Get("domek").Stars(_building));

            _stack.Execute(new RemoveWallCommand(0, _building.GetFloor(0).Walls.First(w => w.Module == WallModule.Solid).Edge));
            Assert.AreEqual(0, Get("domek").Stars(_building));
        }

        [Test]
        public void Ogrodek_NeedsAClosedFence()
        {
            Cells(0, 5, 5, 10, 8);
            Outline(0, 1, 6);
            Roof(0, 5, 5, RoofKind.Flat);
            Fence(2, 2, 14, 12);
            Assert.AreEqual(3, Get("ogrodek").Stars(_building));

            _stack.Execute(new RemoveFenceCommand(new EdgeId(V(8, 1), EdgeDir.North)));
            Assert.AreEqual(0, HouseMeasures.IsFenced(_building));
            Assert.AreEqual(0, Get("ogrodek").Stars(_building));
        }

        [Test]
        public void Narozny_ThreeStars()
        {
            Cells(0, 5, 5, 10, 8);
            Cells(0, 5, 9, 7, 11);
            Outline(0, 2, 4);
            Line(0, 5, 9, 8, 9);
            Line(0, 8, 5, 8, 9);
            Roof(0, 5, 5, RoofKind.Flat);

            Assert.AreEqual(3, Get("narozny").Stars(_building));
        }

        [Test]
        public void Pietro_ThreeStars()
        {
            Cells(0, 5, 5, 10, 8);
            _stack.Execute(new PlaceStairsCommand(0, new StairsData(V(5, 7), 1)));
            Cells(1, 5, 5, 10, 8);
            Outline(0, 1, 2);
            Outline(1, 0, 6);
            Roof(1, 5, 5, RoofKind.Gable);

            Assert.AreEqual(3, Get("pietro").Stars(_building));
        }

        [Test]
        public void Wieza_ThreeStars()
        {
            Cells(0, 5, 5, 8, 7);
            _stack.Execute(new PlaceStairsCommand(0, new StairsData(V(5, 6), 1)));
            Cells(1, 5, 5, 8, 7);
            Outline(0, 1, 3);
            Outline(1, 0, 5);
            Roof(1, 5, 5, RoofKind.Flat);

            Assert.AreEqual(3, Get("wieza").Stars(_building));
        }

        [Test]
        public void Rezydencja_ThreeStars()
        {
            Cells(0, 5, 5, 16, 10);
            _stack.Execute(new PlaceStairsCommand(0, new StairsData(V(5, 9), 1)));
            Cells(1, 5, 5, 10, 10);
            Outline(0, 2, 8);
            Outline(1, 0, 8);
            Line(0, 11, 5, 11, 11);
            Line(0, 14, 5, 14, 11);
            Line(1, 8, 5, 8, 9);
            Line(0, 11, 8, 17, 8);
            Roof(0, 12, 5, RoofKind.Gable);
            Roof(1, 5, 5, RoofKind.Gable);
            Fence(2, 2, 20, 14);

            Assert.AreEqual(3, Get("rezydencja").Stars(_building));
        }

        [Test]
        public void Progress_KeepsTheBestResult_UnlocksTheNext_AndSurvivesSaving()
        {
            string path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
            try
            {
                var service = new ProgressService(path);
                CommissionProgress progress = service.Load();
                Assert.IsTrue(progress.IsUnlocked(CommissionCatalog.All, 0));
                Assert.IsFalse(progress.IsUnlocked(CommissionCatalog.All, 1));

                progress.Record("domek", 2);
                progress.Record("domek", 1);
                service.Save(progress);

                CommissionProgress loaded = service.Load();
                Assert.AreEqual(2, loaded.GetStars(CommissionCatalog.All[0]));
                Assert.IsTrue(loaded.IsUnlocked(CommissionCatalog.All, 1));
                Assert.IsFalse(loaded.IsUnlocked(CommissionCatalog.All, 2));

                File.WriteAllText(path, "not json");
                Assert.IsEmpty(service.Load().Stars);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}
