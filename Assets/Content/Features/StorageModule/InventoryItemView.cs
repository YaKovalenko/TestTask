using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Content.Features.StorageModule
{
    public class InventoryItemView : MonoBehaviour
    {
        [SerializeField]
        private Image _icon;
        
        [SerializeField]
        private TextMeshProUGUI _countText;
        
        [SerializeField]
        private TextMeshProUGUI _weightText;

        public void SetData(Sprite icon, int count, float weight)
        {
            _icon.sprite = icon;
            _countText.text = count.ToString();
            _weightText.text = weight.ToString();
        }
    }
}