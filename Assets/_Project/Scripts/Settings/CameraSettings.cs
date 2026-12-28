using UnityEngine;

namespace HouseBuilder.Settings
{
    /// <summary>Keeps the camera's field of view equal to the player's setting.</summary>
    [RequireComponent(typeof(Camera))]
    public class CameraSettings : MonoBehaviour
    {
        private Camera _camera;

        private void Awake() => _camera = GetComponent<Camera>();

        private void OnEnable()
        {
            GameSettings.Changed += Apply;
            Apply();
        }

        private void OnDisable() => GameSettings.Changed -= Apply;

        private void Apply() => _camera.fieldOfView = GameSettings.FieldOfView;
    }
}
