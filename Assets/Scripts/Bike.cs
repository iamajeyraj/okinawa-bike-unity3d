using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using DG.Tweening;
using System;

namespace Sam.Bikes {
    [System.Serializable]
    public class Bike : MonoBehaviour {
        [SerializeField] internal BikeInfo bikeInfo;
        [SerializeField] BodyConfiguration bodyConfiguration;
        [SerializeField] List<MaterialConfiguration> materialConfigurations;
        [SerializeField] public List<SpecificationConfiguration> specificationConfigurations;
        [SerializeField] List<BikeFeatureParts> bikeFeatureParts;

        private void Start() {
            UpdateMaterialConfiguration(bodyConfiguration.variants[0]);
            bikeFeatureParts = GetComponentsInChildren<BikeFeatureParts>().ToList();
        }

        public void UpdateMaterialConfiguration(Variant variant) {
            if (bodyConfiguration.variants.Count > 0) {
                int index = bodyConfiguration.variants.FindIndex(x => x.variantName == variant.variantName);
                bodyConfiguration.material.color = bodyConfiguration.variants[index].color;
                foreach (MaterialConfiguration materialConfiguration in materialConfigurations) {
                    materialConfiguration.material.color = materialConfiguration.colors[index];
                }
            }
        }

        public List<BikeFeatureParts> GetBikeFeatureParts() {
            return bikeFeatureParts;
        }

        public BodyConfiguration GetBodyConfigurations() {
            return bodyConfiguration;
        }

        public List<SpecificationConfiguration> GetSpecificationConfigurations() {
            return specificationConfigurations;
        }

        public void changePosition(Vector3 position,float duration,Action action = null) {
            transform.DOMove(position, duration).SetEase(Ease.Linear).OnComplete(()=> {
                if (action != null){
                    action.Invoke();
                }
            });
        }
    }
}
