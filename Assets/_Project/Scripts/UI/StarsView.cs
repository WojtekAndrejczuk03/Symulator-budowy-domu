using UnityEngine;
using UnityEngine.UI;

namespace HouseBuilder.UI
{
    /// <summary>A row of stars, the first ones lit.</summary>
    public class StarsView : MonoBehaviour
    {
        [SerializeField] private Image[] _stars;
        [SerializeField] private Color _lit = Color.yellow;
        [SerializeField] private Color _unlit = Color.gray;

        public void Show(int count)
        {
            for (int i = 0; i < _stars.Length; i++)
            {
                _stars[i].color = i < count ? _lit : _unlit;
            }
        }
    }
}
