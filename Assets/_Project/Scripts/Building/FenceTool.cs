using System.Collections.Generic;
using HouseBuilder.Commands;
using HouseBuilder.Model;
using HouseBuilder.View;
using UnityEngine.InputSystem;

namespace HouseBuilder.Building
{
    /// <summary>
    /// Draws a fence on the ground around the house, like walls. Q / E switches to the gate, which is
    /// placed with one click, on an empty edge or in place of a fence panel.
    /// </summary>
    public class FenceTool : LineTool
    {
        private FenceKind _kind = FenceKind.Panel;

        public override string DisplayName => "Płot";

        protected override float ElementHeight => FenceMesh.PostHeight;
        protected override float ElementThickness => FenceMesh.PostWidth;
        protected override bool PlacesSingleEdge => _kind == FenceKind.Gate;

        protected override string IdleHint
        {
            get
            {
                if (!WorksOnFloor(ActiveFloor))
                {
                    return "Płot stawia się na parterze [PgDn]";
                }

                return _kind == FenceKind.Gate ? "Furtka   ·   zmień na płot [Q/E]" : "Płot   ·   zmień na furtkę [Q/E]";
            }
        }

        protected override float BaseHeight(int floor) => 0f;

        protected override bool WorksOnFloor(int floor) => floor == 0;

        protected override bool CanPlace(int floor, EdgeId edge) =>
            FenceRules.CanPlace(Building, new FenceData(edge, _kind));

        protected override ICommand CreateCommand(int floor, IEnumerable<EdgeId> edges) =>
            new PlaceFencesCommand(edges, _kind);

        protected override void HandleKeys(Keyboard keyboard)
        {
            if (!IsDrawing && (keyboard.qKey.wasPressedThisFrame || keyboard.eKey.wasPressedThisFrame))
            {
                _kind = _kind == FenceKind.Panel ? FenceKind.Gate : FenceKind.Panel;
            }
        }
    }
}
