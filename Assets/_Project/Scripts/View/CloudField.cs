using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace HouseBuilder.View
{
    /// <summary>
    /// Puffy clouds drifting slowly over the object's position. A cloud leaving on one side comes back
    /// on the other; near both ends it is scaled down, so it does not pop in or out.
    /// </summary>
    public class CloudField : MonoBehaviour
    {
        [SerializeField] private Material _material;
        [SerializeField] private int _count = 16;
        [SerializeField] private float _radius = 95f;
        [SerializeField] private float _speed = 0.8f;
        [SerializeField] private int _seed = 3;

        private const int VariantCount = 3;
        private const int BlobsPerCloud = 5;
        private const float LowestAltitude = 30f;
        private const float HighestAltitude = 46f;

        // Part of the way at each end on which a cloud grows or shrinks.
        private const float FadeRange = 25f;

        private readonly List<Mesh> _meshes = new List<Mesh>();
        private readonly List<Cloud> _clouds = new List<Cloud>();

        private sealed class Cloud
        {
            public Transform Transform;
            public Vector3 Position;
            public float Scale;
        }

        private void Start()
        {
            var random = new System.Random(_seed);
            float Next(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());

            for (int i = 0; i < VariantCount; i++)
            {
                var data = new MeshData();
                for (int blob = 0; blob < BlobsPerCloud; blob++)
                {
                    float along = blob - (BlobsPerCloud - 1) / 2f;
                    float radius = Next(1.5f, 2.3f) - Mathf.Abs(along) * 0.35f;
                    BlobMesh.Append(data, new Vector3(along * 1.7f, radius * 0.35f, Next(-0.7f, 0.7f)),
                        new Vector3(radius * 1.15f, radius * 0.75f, radius), 10, 16);
                }

                var mesh = new Mesh { name = $"Cloud{i}" };
                data.ApplyTo(mesh);
                _meshes.Add(mesh);
            }

            for (int i = 0; i < _count; i++)
            {
                var cloudObject = new GameObject("Cloud") { layer = gameObject.layer };
                cloudObject.transform.SetParent(transform, false);
                cloudObject.transform.localRotation = Quaternion.Euler(0f, Next(-25f, 25f), 0f);
                cloudObject.AddComponent<MeshFilter>().sharedMesh = _meshes[i % VariantCount];
                var cloudRenderer = cloudObject.AddComponent<MeshRenderer>();
                cloudRenderer.sharedMaterial = _material;
                cloudRenderer.shadowCastingMode = ShadowCastingMode.Off;

                // Evenly spread over the depth, so the clouds do not bunch up.
                float depth = Mathf.Lerp(-_radius, _radius, (i + 0.5f) / _count);
                _clouds.Add(new Cloud
                {
                    Transform = cloudObject.transform,
                    Position = new Vector3(Next(-_radius, _radius), Next(LowestAltitude, HighestAltitude), depth),
                    Scale = Next(1.4f, 2.6f)
                });
            }
        }

        private void OnDestroy()
        {
            foreach (Mesh mesh in _meshes)
            {
                Destroy(mesh);
            }
        }

        private void Update()
        {
            foreach (Cloud cloud in _clouds)
            {
                cloud.Position.x += _speed * Time.deltaTime;
                if (cloud.Position.x > _radius)
                {
                    cloud.Position.x -= 2f * _radius;
                }

                float toEnd = _radius - Mathf.Abs(cloud.Position.x);
                cloud.Transform.localPosition = cloud.Position;
                cloud.Transform.localScale = Vector3.one * (cloud.Scale * Mathf.SmoothStep(0f, 1f, toEnd / FadeRange));
            }
        }
    }
}
