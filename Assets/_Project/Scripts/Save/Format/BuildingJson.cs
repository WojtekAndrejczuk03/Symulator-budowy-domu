using System.Collections.Generic;
using System.IO;
using System.Linq;
using HouseBuilder.Model;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using UnityEngine;

namespace HouseBuilder.Save
{
    /// <summary>
    /// Converts a building to and from the JSON of save files. The file has its own classes, so the
    /// model can change without breaking old saves. Everything read from a file is checked: a damaged
    /// or hand-edited file is rejected as a whole instead of producing a broken house.
    /// </summary>
    public static class BuildingJson
    {
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            Converters = { new StringEnumConverter { AllowIntegerValues = false } }
        };

        public static string Serialize(BuildingSnapshot building)
        {
            var file = new BuildingFile
            {
                Version = BuildingData.CurrentVersion,
                Floors = building.Floors.Select(ToFile).ToList(),
                Fences = building.Fences.Select(fence => new FenceFile
                {
                    X = fence.Edge.Cell.x,
                    Y = fence.Edge.Cell.y,
                    Dir = fence.Edge.Dir,
                    Kind = fence.Kind
                }).ToList()
            };
            return JsonConvert.SerializeObject(file, Settings);
        }

        /// <exception cref="InvalidDataException">The text is not a valid save file.</exception>
        public static BuildingSnapshot Deserialize(string json)
        {
            BuildingFile file;
            try
            {
                file = JsonConvert.DeserializeObject<BuildingFile>(json, Settings);
            }
            catch (JsonException exception)
            {
                throw new InvalidDataException("The save file is not valid JSON of a building.", exception);
            }

            Require(file?.Floors != null, "no building data");
            Require(file.Version >= 1 && file.Version <= BuildingData.CurrentVersion,
                $"unsupported version {file.Version}");
            Require(file.Floors.Count <= GridSettings.MaxFloors, "too many storeys");

            // Saves made before fences were added have no such list.
            List<FloorSnapshot> floors = file.Floors.Select(FromFile).ToList();
            var fences = new List<FenceData>();
            var foundation = new HashSet<Vector2Int>(floors.Take(1).SelectMany(floor => floor.Cells));
            foreach (FenceFile fence in file.Fences ?? new List<FenceFile>())
            {
                Require(fence != null, "empty fence");
                EdgeId edge = ReadEdge(fence.X, fence.Y, fence.Dir);
                Require(!foundation.Contains(edge.Cell) && !foundation.Contains(edge.OtherCell),
                    $"the fence on {edge} touches the foundation");
                fences.Add(new FenceData(edge, fence.Kind));
            }

            return new BuildingSnapshot(floors, fences);
        }

        private static FloorFile ToFile(FloorSnapshot floor)
        {
            return new FloorFile
            {
                Cells = floor.Cells.Select(cell => new[] { cell.x, cell.y }).ToList(),
                Walls = floor.Walls.Select(wall => new WallFile
                {
                    X = wall.Edge.Cell.x,
                    Y = wall.Edge.Cell.y,
                    Dir = wall.Edge.Dir,
                    Module = wall.Module,
                    Variant = wall.Variant,
                    Orientation = wall.Orientation,
                    Exterior = wall.Exterior,
                    Finish = wall.Finish
                }).ToList(),
                Stairs = floor.Stairs.Select(stairs => new StairsFile
                {
                    X = stairs.Start.x,
                    Y = stairs.Start.y,
                    Direction = stairs.Direction
                }).ToList(),
                Roofs = floor.Roofs.Select(roof => new RoofFile
                {
                    X = roof.Anchor.x,
                    Y = roof.Anchor.y,
                    Kind = roof.Kind,
                    RidgeAlongX = roof.RidgeAlongX,
                    Color = roof.Color
                }).ToList()
            };
        }

        private static FloorSnapshot FromFile(FloorFile floor)
        {
            Require(floor?.Cells != null && floor.Walls != null && floor.Stairs != null && floor.Roofs != null,
                "incomplete storey");
            return new FloorSnapshot(floor.Cells.Select(ReadCell), floor.Walls.Select(ReadWall),
                floor.Stairs.Select(ReadStairs), floor.Roofs.Select(ReadRoof));
        }

        private static Vector2Int ReadCell(int[] coordinates)
        {
            Require(coordinates != null && coordinates.Length == 2, "a cell needs two coordinates");
            return ReadCell(coordinates[0], coordinates[1]);
        }

        private static Vector2Int ReadCell(int x, int y)
        {
            var cell = new Vector2Int(x, y);
            Require(GridMath.IsInsidePlot(cell), $"cell {cell} lies outside the plot");
            return cell;
        }

        // The cell of an edge on the plot's lower border lies just outside the plot.
        private static EdgeId ReadEdge(int x, int y, EdgeDir dir)
        {
            var edge = new EdgeId(new Vector2Int(x, y), dir);
            Require(GridMath.IsInsidePlot(edge.Cell) || GridMath.IsInsidePlot(edge.OtherCell),
                $"{edge} lies outside the plot");
            return edge;
        }

        private static WallData ReadWall(WallFile wall)
        {
            Require(wall != null, "empty wall");

            EdgeId edge = ReadEdge(wall.X, wall.Y, wall.Dir);
            RequireInRange(wall.Variant, WallModuleVariants.Count(wall.Module), "wall variant");
            RequireInRange(wall.Orientation, DoorOrientation.Count, "door orientation");
            return new WallData(edge, wall.Module, wall.Variant, wall.Exterior, wall.Orientation, wall.Finish);
        }

        private static StairsData ReadStairs(StairsFile stairs)
        {
            Require(stairs != null, "empty stairs");
            RequireInRange(stairs.Direction, StairsData.DirectionCount, "stairs direction");
            return new StairsData(ReadCell(stairs.X, stairs.Y), stairs.Direction);
        }

        private static RoofData ReadRoof(RoofFile roof)
        {
            Require(roof != null, "empty roof");
            RequireInRange(roof.Color, RoofData.ColorCount, "roof color");
            return new RoofData(ReadCell(roof.X, roof.Y), roof.Kind, roof.RidgeAlongX, roof.Color);
        }

        private static void RequireInRange(int value, int count, string name)
        {
            Require(value >= 0 && value < count, $"{name} {value} out of range");
        }

        private static void Require(bool condition, string problem)
        {
            if (!condition)
            {
                throw new InvalidDataException($"Invalid save file: {problem}.");
            }
        }

        private sealed class BuildingFile
        {
            [JsonProperty("version")] public int Version;
            [JsonProperty("floors")] public List<FloorFile> Floors;
            [JsonProperty("fences")] public List<FenceFile> Fences;
        }

        private sealed class FenceFile
        {
            [JsonProperty("x")] public int X;
            [JsonProperty("y")] public int Y;
            [JsonProperty("dir")] public EdgeDir Dir;
            [JsonProperty("kind")] public FenceKind Kind;
        }

        private sealed class FloorFile
        {
            [JsonProperty("cells")] public List<int[]> Cells;
            [JsonProperty("walls")] public List<WallFile> Walls;
            [JsonProperty("stairs")] public List<StairsFile> Stairs;
            [JsonProperty("roofs")] public List<RoofFile> Roofs;
        }

        private sealed class WallFile
        {
            [JsonProperty("x")] public int X;
            [JsonProperty("y")] public int Y;
            [JsonProperty("dir")] public EdgeDir Dir;
            [JsonProperty("module")] public WallModule Module;
            [JsonProperty("variant")] public int Variant;
            [JsonProperty("orientation")] public int Orientation;
            [JsonProperty("exterior")] public bool Exterior;

            // Missing in saves made before painting was added; then it is the first finish.
            [JsonProperty("finish")] public WallFinish Finish;
        }

        private sealed class StairsFile
        {
            [JsonProperty("x")] public int X;
            [JsonProperty("y")] public int Y;
            [JsonProperty("direction")] public int Direction;
        }

        private sealed class RoofFile
        {
            [JsonProperty("x")] public int X;
            [JsonProperty("y")] public int Y;
            [JsonProperty("kind")] public RoofKind Kind;
            [JsonProperty("ridgeAlongX")] public bool RidgeAlongX;
            [JsonProperty("color")] public int Color;
        }
    }
}
