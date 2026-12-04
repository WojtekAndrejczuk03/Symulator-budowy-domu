using System.Runtime.CompilerServices;

// Building data may only be changed through commands, so the mutating members of
// BuildingData and FloorData are internal and visible only to the command assembly
// (and to the tests).
[assembly: InternalsVisibleTo("HouseBuilder.Commands")]
[assembly: InternalsVisibleTo("HouseBuilder.Tests.EditMode")]
