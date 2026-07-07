using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sam.Bikes {
    public class ColoursCard : MonoBehaviour,IPointerClickHandler {
        [SerializeField] Variant variant;
        [SerializeField] Image image;

        public void OnPointerClick(PointerEventData eventData) {
            AssetManager.instance.currentBikeScript.UpdateMaterialConfiguration(variant);
        }

        public void UpdateVariant(Variant variant) {
            this.variant = variant;
            image.sprite = variant.thumbnail;
        }
    }
}
