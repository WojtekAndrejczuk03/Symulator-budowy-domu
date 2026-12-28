using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Dimensions of a gable roof over a rectangle. "Across" runs from eave to eave, "along" follows the
    /// ridge. Height 0 is the top of the walls the roof rests on.
    /// </summary>
    public readonly struct GableRoofShape
    {
        private readonly bool _ridgeAlongX;

        /// <param name="min">Lower X / Z corner of the covered area.</param>
        /// <param name="max">Upper X / Z corner of the covered area.</param>
        /// <param name="ridgeAlongX">Ridge direction: along X or along Z.</param>
        /// <param name="halfWall">How far the walls below stand out of the covered area.</param>
        /// <param name="overhang">How far the slabs reach past the covered area; 0 where a taller wall stands.</param>
        public GableRoofShape(Vector2 min, Vector2 max, bool ridgeAlongX, float halfWall, RoofOverhang overhang)
        {
            _ridgeAlongX = ridgeAlongX;
            AcrossMin = ridgeAlongX ? min.y : min.x;
            AcrossMax = ridgeAlongX ? max.y : max.x;
            AlongMin = ridgeAlongX ? min.x : min.y;
            AlongMax = ridgeAlongX ? max.x : max.y;
            EaveMin = AcrossMin - (ridgeAlongX ? overhang.MinZ : overhang.MinX);
            EaveMax = AcrossMax + (ridgeAlongX ? overhang.MaxZ : overhang.MaxX);
            Start = AlongMin - (ridgeAlongX ? overhang.MinX : overhang.MinZ);
            End = AlongMax + (ridgeAlongX ? overhang.MaxX : overhang.MaxZ);
            Middle = (AcrossMin + AcrossMax) / 2f;
            HalfSpan = (AcrossMax - AcrossMin) / 2f + halfWall;
        }

        public float AcrossMin { get; }
        public float AcrossMax { get; }
        public float AlongMin { get; }
        public float AlongMax { get; }

        /// <summary>Lower edges of the two slopes.</summary>
        public float EaveMin { get; }
        public float EaveMax { get; }

        /// <summary>Ends of the slopes along the ridge.</summary>
        public float Start { get; }
        public float End { get; }

        /// <summary>Position of the ridge.</summary>
        public float Middle { get; }

        /// <summary>From the ridge to the outer face of the eaves walls.</summary>
        public float HalfSpan { get; }

        public Vector3 Point(float across, float height, float along) =>
            _ridgeAlongX ? new Vector3(along, height, across) : new Vector3(across, height, along);

        /// <summary>Height of the slab's underside, which touches the top outer edge of the walls.</summary>
        public float Under(float across) => (HalfSpan - Mathf.Abs(across - Middle)) * GableRoofMesh.Pitch;

        /// <summary>Height of the slab's top.</summary>
        public float Over(float across) => Under(across) + GableRoofMesh.Thickness;
    }
}
