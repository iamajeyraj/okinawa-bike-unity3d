using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using System.Linq;
using System;
using System.Collections;

namespace Sam.Bikes {
    public class BottomHUDManager : MonoBehaviour {
        [SerializeField] GameObject featurePanelParent;
        [SerializeField] GameObject featurePanel;
        [SerializeField] GameObject ColorPanel;
        [SerializeField] GameObject ComparePanel;
        [SerializeField] GameObject leftPanel;
        [SerializeField] GameObject middlePanel;
        [SerializeField] GameObject rightPanel;
        [SerializeField] GameObject bikePanel;
        [SerializeField] FeatureCard featureCardPrefab;
        [SerializeField] ColoursCard coloursCard;
        [SerializeField] SideComparisonCard sideComparisonCard;
        [SerializeField] MiddleComparisonCard middleComparisonCard;
        [SerializeField] internal float miniSize, expandSize, offset;
        [SerializeField] Dropdown leftdropDown, rightdropdown;
        [SerializeField] Image comparisionBike, againstBike,similarityCheckBox;
        [SerializeField] HorizontalLayoutGroup horizontalLayoutGroup;
        AssetManager assetManager;
        RectTransform rectTransform;
        bool isExpanded;
        bool removeSimilarities;

        bool RemoveSimilarities {
            get { return removeSimilarities; }
            set {
                if (removeSimilarities != value) {
                    removeSimilarities = value;
                    similarityCheckBox.gameObject.SetActive(removeSimilarities);
                    if (removeSimilarities) {
                        GetBikeSpecificationByBike();
                    } else {
                        ShowComparsion(assetManager.currentBikeScript);
                    }
                }
            }
        }

        private void Start() {
            assetManager = AssetManager.instance;
            rectTransform = GetComponent<RectTransform>();
        }

        public void ShowFeaturePanel(List<BikeFeatureParts> bikeFeatureParts) {
            ColorPanel.SetActive(false);
            ComparePanel.SetActive(false);
            featurePanel.SetActive(true);
            bikePanel.SetActive(false);
            featurePanelParent.SetActive(true);
            DestroyPreviousObjectsInFeaturePanel();
            bikeFeatureParts.ForEach(feature => {
                FeatureCard featureCard = Instantiate(this.featureCardPrefab, featurePanel.transform);
                featureCard.UpdateFeatureCard(feature);
            });
            AnimateBottomHUD(miniSize);
            isExpanded = false;
        }

        void DestroyPreviousObjectsInFeaturePanel() {
            FeatureCard[] featureCards = featurePanel.GetComponentsInChildren<FeatureCard>();
            foreach (FeatureCard featureCard in featureCards) {
                Destroy(featureCard.gameObject);
            }
        }

        void DestroyPreviousObjectsInColorsPanel() {
            ColoursCard[] coloursCard = ColorPanel.GetComponentsInChildren<ColoursCard>();
            foreach (ColoursCard featureCard in coloursCard) {
                Destroy(featureCard.gameObject);
            }
        }

        public void ShowColorPanel(BodyConfiguration bodyConfiguration) {
            DestroyPreviousObjectsInColorsPanel();
            ColorPanel.SetActive(true);
            ComparePanel.SetActive(false);
            bikePanel.SetActive(false);
            featurePanel.SetActive(false);
            featurePanelParent.SetActive(false);
            bodyConfiguration.variants.ForEach(config => {
                ColoursCard colourCard = Instantiate(this.coloursCard, ColorPanel.transform);
                colourCard.UpdateVariant(config);
            });
            AnimateBottomHUD(miniSize);
            isExpanded = false;
        }

        public void ShowComparsion(Bike comparison) {
            ColorPanel.SetActive(false);
            ComparePanel.SetActive(true);
            bikePanel.SetActive(true);
            featurePanel.SetActive(false);
            featurePanelParent.SetActive(false);
            isExpanded = true;
            AnimateBottomHUD(expandSize);
            leftdropDown.value = leftdropDown.options.FindIndex(x => x.text == comparison.bikeInfo.bikeName);
            OnLeftDropDownChanged();
            OnRightDropDownChanged();
            middlePanel.GetComponentsInChildren<MiddleComparisonCard>().ToList().ForEach(x => Destroy(x.gameObject));
            assetManager.GetBikeByName(leftdropDown.options[rightdropdown.value].text).GetSpecificationConfigurations().ForEach(specs => {
                MiddleComparisonCard middleComparison = Instantiate(middleComparisonCard, middlePanel.transform);
                middleComparison.UpdateText(specs.bikeFeature);
            });
            StartCoroutine(AddSpacing());
        }

        IEnumerator AddSpacing() {
            yield return new WaitForEndOfFrame();
            horizontalLayoutGroup.spacing += 0.0001f;
            StopCoroutine("AddSpacing");
        }

        public void OnLeftDropDownChanged() {
            RemoveSimilarities = false;
            DestroyPreviousObjectsInGridCells(true);
            string bikeName = leftdropDown.options[leftdropDown.value].text;
            var bike = assetManager.GetBikeByName(bikeName);
            comparisionBike.sprite = bike.bikeInfo.bikeImage;
            bike.GetSpecificationConfigurations().ForEach(specs => {
                SideComparisonCard sideComparison = Instantiate(sideComparisonCard, leftPanel.transform);
                sideComparison.UpdateText(specs.Value, false);
            });
        }

        public void OnRightDropDownChanged() {
            RemoveSimilarities = false;
            DestroyPreviousObjectsInGridCells(false);
            string bikeName = rightdropdown.options[rightdropdown.value].text;
            var bike = assetManager.GetBikeByName(bikeName);
            againstBike.sprite = bike.bikeInfo.bikeImage;
            bike.GetSpecificationConfigurations().ForEach(specs => {
                SideComparisonCard sideComparison = Instantiate(sideComparisonCard, rightPanel.transform);
                sideComparison.UpdateText(specs.Value, true);
            });
        }

        public void GetBikeSpecificationByBike() {
            DestroyPreviousObjectsInGridCells(true);
            DestroyPreviousObjectsInGridCells(false);
            DestroyPreviousMiddleObjectsInGridCells();
            var rightBike = assetManager.GetBikeByName(rightdropdown.options[rightdropdown.value].text);
            var leftBike = assetManager.GetBikeByName(leftdropDown.options[leftdropDown.value].text);
            if (!string.Equals(rightBike.bikeInfo.bikeName, leftBike.bikeInfo.bikeName)) {
                for (int i = 0; i < rightBike.GetSpecificationConfigurations().Count; i++) {
                    try {
                        if (!string.Equals(rightBike.GetSpecificationConfigurations()[i].Value, leftBike.GetSpecificationConfigurations()[i].Value)) {
                            SideComparisonCard sideComparisonLeft = Instantiate(sideComparisonCard, leftPanel.transform);
                            sideComparisonLeft.UpdateText(leftBike.GetSpecificationConfigurations()[i].Value, false);
                            SideComparisonCard sideComparisonRight = Instantiate(sideComparisonCard, rightPanel.transform);
                            sideComparisonRight.UpdateText(rightBike.GetSpecificationConfigurations()[i].Value, true);
                            MiddleComparisonCard middleComparison = Instantiate(middleComparisonCard, middlePanel.transform);
                            middleComparison.UpdateText(leftBike.GetSpecificationConfigurations()[i].bikeFeature);
                        }
                    }catch(Exception e) {
                        Debug.Log("exception" + e.Message);
                    }
                }
            }
            StartCoroutine(AddSpacing());
        }

        public void DestroyPreviousObjectsInGridCells(bool left) {
            if (left) {
                leftPanel.GetComponentsInChildren<SideComparisonCard>().ToList().ForEach(x => Destroy(x.gameObject));
            } else {
                rightPanel.GetComponentsInChildren<SideComparisonCard>().ToList().ForEach(x => Destroy(x.gameObject));
            }
        }

        public void DestroyPreviousMiddleObjectsInGridCells() {
            middlePanel.GetComponentsInChildren<MiddleComparisonCard>().ToList().ForEach(x => Destroy(x.gameObject));
        }

        public void AnimateBottomHUD(float size) {
            if (isExpanded)
                DOTween.To(() => -rectTransform.offsetMax.y, x => offset = x, size, 0.5f).OnUpdate(UpdateUI).OnComplete(UpdateUI);
        }

        public void FeedDropDownOption(List<string> bikeNames) {
            leftdropDown.AddOptions(bikeNames);
            rightdropdown.AddOptions(bikeNames);
        }

        void UpdateUI() {
            rectTransform.offsetMax = new Vector2(0, -offset);
        }

        public void UpdateSimilarities() {
            RemoveSimilarities = !RemoveSimilarities;
        }
    }
}
