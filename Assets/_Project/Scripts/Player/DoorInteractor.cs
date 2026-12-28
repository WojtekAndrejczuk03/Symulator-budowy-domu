using System.Collections.Generic;
using HouseBuilder.Building;
using HouseBuilder.Model;
using HouseBuilder.View;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace HouseBuilder.Player
{
    /// <summary>
    /// Opens and closes the door or gate the player looks at with E, in walk and build mode alike.
    /// While the window, door, roof, fence or paint tool is active, E switches its variant instead.
    /// </summary>
    public class DoorInteractor : MonoBehaviour
    {
        [SerializeField] private Camera _camera;
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private TMP_Text _prompt;
        [SerializeField] private float _reach = 2.5f;

        // How far behind the hit surface to look, and how far around it to search for door leaves.
        private const float PushIntoWall = 0.05f;
        private const float SearchRadius = 1.2f;

        private static readonly Vector3 ScreenCenter = new Vector3(0.5f, 0.5f, 0f);
        private static readonly Collider[] Nearby = new Collider[16];

        private void Update()
        {
            SwingingLeaf door = KeyIsFree() ? DoorInSight() : null;

            if (_prompt != null)
            {
                _prompt.gameObject.SetActive(door != null);
                if (door != null)
                {
                    _prompt.text = (door.IsOpen ? "[E] zamknij " : "[E] otwórz ") + door.PromptName;
                }
            }

            Keyboard keyboard = Keyboard.current;
            if (door != null && keyboard != null && keyboard.eKey.wasPressedThisFrame)
            {
                door.Toggle();
            }
        }

        private bool KeyIsFree()
        {
            return !(_controller.IsBuildMode && _controller.ActiveTool is OpeningTool or RoofTool or FenceTool or PaintTool);
        }

        private SwingingLeaf DoorInSight()
        {
            Ray ray = _camera.ViewportPointToRay(ScreenCenter);
            if (!Physics.Raycast(ray, out RaycastHit hit, _reach, Physics.DefaultRaycastLayers,
                    QueryTriggerInteraction.Ignore))
            {
                return null;
            }

            var door = hit.collider.GetComponent<SwingingLeaf>();
            if (door != null)
            {
                return door;
            }

            // Looking at the frame or into the open doorway also counts.
            EdgeId edge = GridMath.NearestEdge(hit.point - hit.normal * PushIntoWall);
            foreach (DoorLeaf leaf in FindDoorsNear(hit.point))
            {
                if (leaf.Wall.Edge == edge)
                {
                    return leaf;
                }
            }

            return null;
        }

        private static IEnumerable<DoorLeaf> FindDoorsNear(Vector3 point)
        {
            int count = Physics.OverlapSphereNonAlloc(point, SearchRadius, Nearby, Physics.DefaultRaycastLayers,
                QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                var leaf = Nearby[i].GetComponent<DoorLeaf>();
                if (leaf != null)
                {
                    yield return leaf;
                }
            }
        }
    }
}
