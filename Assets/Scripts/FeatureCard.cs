using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Sam.Bikes {
    public class FeatureCard : MonoBehaviour,IPointerClickHandler {
        [SerializeField] internal Image image;
        [SerializeField] BikeFeatureParts bikeFeatureParts;

        public void OnPointerClick(PointerEventData eventData) {
            AssetManager.instance.DisableAllFeatureParts();
            AssetManager.instance.CurrentFeatureIndex = AssetManager.instance.bikeFeatureParts.FindIndex(x => x.featureName == bikeFeatureParts.featureName);
            bikeFeatureParts.FocusFeature();
        }

        public void UpdateFeatureCard(BikeFeatureParts bikeFeatureParts) {
            this.bikeFeatureParts = bikeFeatureParts;
            image.sprite = bikeFeatureParts.featurePhoto;
        }
    }
}
