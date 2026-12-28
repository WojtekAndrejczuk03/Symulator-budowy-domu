using HouseBuilder.Building;
using HouseBuilder.Player;
using UnityEngine;

namespace HouseBuilder.UI
{
    /// <summary>Stops the game under a full-screen panel and frees the mouse.</summary>
    public class GamePause : MonoBehaviour
    {
        [SerializeField] private BuildToolController _controller;
        [SerializeField] private FirstPersonController _player;
        [SerializeField] private DoorInteractor _doors;

        public bool IsPaused { get; private set; }

        public void SetPaused(bool paused)
        {
            IsPaused = paused;
            Time.timeScale = paused ? 0f : 1f;
            _controller.SetSuspended(paused);
            _doors.enabled = !paused;
            _player.enabled = !paused; // also frees or captures the mouse
        }
    }
}
