using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace Sam.Bikes {
    public class Navigation : MonoBehaviour,IPointerClickHandler {
        [SerializeField] Mode mode;
        [SerializeField] GameObject selector;

        public void OnPointerClick(PointerEventData eventData) {
            AssetManager.instance.CurrentMode = mode;
            if (selector != null){
                selector.transform.DOMoveX(transform.position.x, 0.3f);
            }
        }
    }
}
