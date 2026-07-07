using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Sam.Bikes {
    public class Navigator : MonoBehaviour, IPointerClickHandler {
        [SerializeField] int direction;
        public void OnPointerClick(PointerEventData eventData) {
            if (AssetManager.instance.CurrentMode == Mode.Bikes) {
                AssetManager.instance.CurrentBikeIndex += direction;
            } else if (AssetManager.instance.CurrentMode == Mode.Features) {
                AssetManager.instance.CurrentFeatureIndex += direction;
            }
        }
    }
}
