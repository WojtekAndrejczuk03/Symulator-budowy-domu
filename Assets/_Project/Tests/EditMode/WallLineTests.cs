using System.Linq;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using NUnit.Framework;
using UnityEngine;

namespace HouseBuilder.Tests
{
    public class WallLineTests
    {
        private BuildingData _building;
        private CommandStack _stack;

        [SetUp]
        public void SetUp()
        {
            _building = new BuildingData();
            _stack = new CommandStack(_building);
        }

        private FloorData Ground => _building.GetFloor(0);

        private void AddFoundation(int width, int depth)
        {
            _stack.Execute(EditFootprintCommand.Add(0,
                CellRect.FromCorners(Vector2Int.zero, new Vector2Int(width - 1, depth - 1)).Cells()));
        }

        [Test]
        public void Between_SnapsToTheAxisWithTheLargerMove()
        {
            WallLine alongX = WallLine.Between(new Vector2Int(1, 1), new Vector2Int(5, 2));
            WallLine alongZ = WallLine.Between(new Vector2Int(1, 1), new Vector2Int(2, -3));

            Assert.AreEqual(new Vector2Int(5, 1), alongX.End);
            Assert.IsTrue(alongX.AlongX);
            Assert.AreEqual(new Vector2Int(1, -3), alongZ.End);
            Assert.IsFalse(alongZ.AlongX);
        }

        [Test]
        public void Edges_AlongX_AreNorthEdgesOfTheCellsBelow()
        {
            WallLine line = WallLine.Between(new Vector2Int(3, 2), new Vector2Int(1, 2));

            CollectionAssert.AreEqual(new[]
            {
                new EdgeId(new Vector2Int(1, 1), EdgeDir.North),
                new EdgeId(new Vector2Int(2, 1), EdgeDir.North)
            }, line.Edges().ToArray());
            Assert.AreEqual(2, line.Length);
        }

        [Test]
        public void Edges_AlongZ_AreEastEdgesOfTheCellsToTheLeft()
        {
            WallLine line = WallLine.Between(new Vector2Int(2, 0), new Vector2Int(2, 3));

            CollectionAssert.AreEqual(new[]
            {
                new EdgeId(new Vector2Int(1, 0), EdgeDir.East),
                new EdgeId(new Vector2Int(1, 1), EdgeDir.East),
                new EdgeId(new Vector2Int(1, 2), EdgeDir.East)
            }, line.Edges().ToArray());
        }

        [Test]
        public void Edges_EveryEdgeRunsBetweenTheLineVertices()
        {
            WallLine line = WallLine.Between(new Vector2Int(4, 1), new Vector2Int(4, 4));

            foreach (EdgeId edge in line.Edges())
            {
                Assert.AreEqual(4, edge.StartVertex.x);
                Assert.AreEqual(4, edge.EndVertex.x);
            }
        }

        [Test]
        public void Edges_SingleVertex_IsEmpty()
        {
            WallLine line = WallLine.Between(new Vector2Int(2, 2), new Vector2Int(2, 2));

            Assert.IsEmpty(line.Edges());
            Assert.AreEqual(0, line.Length);
        }

        [Test]
        public void CanPlaceWall_NeedsAnEmptyEdgeNextToTheFootprint()
        {
            AddFoundation(4, 3);

            Assert.IsTrue(WallLine.CanPlaceWall(Ground, new EdgeId(new Vector2Int(1, 0), EdgeDir.East)),
                "interior edge");
            Assert.IsTrue(WallLine.CanPlaceWall(Ground, new EdgeId(new Vector2Int(0, -1), EdgeDir.North)),
                "outline edge");
            _stack.Execute(new PlaceWallsCommand(0, new[] { new EdgeId(new Vector2Int(1, 0), EdgeDir.East) }));
            Assert.IsFalse(WallLine.CanPlaceWall(Ground, new EdgeId(new Vector2Int(1, 0), EdgeDir.East)),
                "edge that already holds a wall");
            Assert.IsFalse(WallLine.CanPlaceWall(Ground, new EdgeId(new Vector2Int(10, 10), EdgeDir.East)),
                "edge far from the footprint");
        }

        [Test]
        public void PlaceWalls_SkipsTakenAndOutsideEdges_UndoRemovesOnlyPlaced()
        {
            AddFoundation(4, 3);
            _stack.Execute(new PlaceWallsCommand(0, new[] { new EdgeId(new Vector2Int(1, 2), EdgeDir.East) }));
            int wallsBefore = Ground.Walls.Count;

            // Vertical line x = 2 from z = -1 to z = 4: one edge below and one above the
            // foundation are outside it, the top one inside is taken, two are free.
            WallLine line = WallLine.Between(new Vector2Int(2, -1), new Vector2Int(2, 4));
            Assert.IsTrue(_stack.Execute(new PlaceWallsCommand(0, line.Edges())));

            Assert.AreEqual(wallsBefore + 2, Ground.Walls.Count);
            Assert.IsTrue(Ground.TryGetWall(new EdgeId(new Vector2Int(1, 1), EdgeDir.East), out WallData wall));
            Assert.AreEqual(WallModule.Solid, wall.Module);
            Assert.IsFalse(wall.Exterior);

            _stack.Undo();

            Assert.AreEqual(wallsBefore, Ground.Walls.Count);
        }

        [Test]
        public void PlaceWalls_NothingToPlace_IsNotRecorded()
        {
            AddFoundation(2, 2);
            WallLine outline = WallLine.Between(new Vector2Int(0, 0), new Vector2Int(2, 0));
            _stack.Execute(new PlaceWallsCommand(0, outline.Edges()));
            int undoBefore = _stack.UndoCount;

            Assert.IsFalse(_stack.Execute(new PlaceWallsCommand(0, outline.Edges())));
            Assert.AreEqual(undoBefore, _stack.UndoCount);
        }

        [Test]
        public void NearestVertex_RoundsToTheClosestCorner()
        {
            Assert.AreEqual(new Vector2Int(2, 3), GridMath.NearestVertex(new Vector3(2.4f, 0f, 2.6f)));
            Assert.AreEqual(new Vector2Int(3, 3), GridMath.NearestVertex(new Vector3(2.6f, 5f, 3.4f)));
        }
    }
}
