using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sam.Bikes {
    public class ScooterSelectionButton : MonoBehaviour, IPointerClickHandler {

        [SerializeField] Text text;
        [SerializeField] string bikeName;

        public void OnPointerClick(PointerEventData eventData) {
            AssetManager.instance.OnBikeDropDownChange(bikeName);
        }

        private void Awake() {
            text = GetComponentInChildren<Text>();
        }
    }
}
