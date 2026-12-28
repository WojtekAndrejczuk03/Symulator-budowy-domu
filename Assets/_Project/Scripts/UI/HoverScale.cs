using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace HouseBuilder.UI
{
    /// <summary>Slightly enlarges a button under the mouse.</summary>
    [RequireComponent(typeof(Button))]
    public class HoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private float _scale = 1.05f;

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (GetComponent<Button>().interactable)
            {
                transform.localScale = Vector3.one * _scale;
            }
        }

        public void OnPointerExit(PointerEventData eventData) => transform.localScale = Vector3.one;

        private void OnDisable() => transform.localScale = Vector3.one;
    }
}
