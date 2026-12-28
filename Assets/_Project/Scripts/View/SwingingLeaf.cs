using UnityEngine;

namespace HouseBuilder.View
{
    /// <summary>
    /// Something the player opens and closes: swings between two rotations around its origin when toggled.
    /// The open state is not part of the building data, so it is not saved and not undone.
    /// </summary>
    public abstract class SwingingLeaf : MonoBehaviour
    {
        // Degrees per second.
        private const float SwingSpeed = 240f;

        private Quaternion _closed;
        private Quaternion _open;

        public bool IsOpen { get; private set; }

        /// <summary>What the player opens, for the prompt: "otwórz ...".</summary>
        public abstract string PromptName { get; }

        protected void InitSwing(Quaternion closed, Quaternion open)
        {
            _closed = closed;
            _open = open;
            transform.rotation = closed;
        }

        public void Toggle()
        {
            IsOpen = !IsOpen;
        }

        private void Update()
        {
            Quaternion target = IsOpen ? _open : _closed;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target, SwingSpeed * Time.deltaTime);
        }
    }
}
