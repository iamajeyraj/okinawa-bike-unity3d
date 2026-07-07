using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;

namespace Sam.Bikes {
    public class AssetManager : MonoBehaviour {
        [SerializeField] List<Bike> bikes = new List<Bike>();
        [SerializeField] CameraMovement cameraMovement;
        [SerializeField] BottomHUDManager bottomHUDManager;
        [SerializeField] GameObject centerPanel, topPanel, navigationPanel;
        [SerializeField] Mode currentMode;
        [SerializeField] Camera secondaryCamera;
        [SerializeField] GameObject parentLeft, parentRight, parentCenter;
        [SerializeField] Image bikeNameLogo, bikeMoto, BikeListings;
        [SerializeField] List<Bike> bikeActiveGameObject;
        [SerializeField] Dropdown bikeDropdown;
        [SerializeField] GameObject scooterPopUp;
        int currentBikeIndex, currentFeatureIndex, bikeLeftIndex, bikeRightIndex;
        public Bike currentBikeScript;
        public static AssetManager instance;
        internal List<BikeFeatureParts> bikeFeatureParts = new List<BikeFeatureParts>();


        public int CurrentBikeIndex {
            get { return currentBikeIndex; }
            set {
                currentBikeIndex = value;
                if (currentBikeIndex >= bikeActiveGameObject.Count) {
                    currentBikeIndex = 0;
                } else if (currentBikeIndex < 0) {
                    currentBikeIndex = bikeActiveGameObject.Count - 1;
                }
                UpdateBikeByIndex(currentBikeIndex);
            }
        }

        public int CurrentFeatureIndex {
            get { return currentFeatureIndex; }
            set {
                if (value < bikeFeatureParts.Count && value >= 0) {
                    UpdateFeatureByIndex(value);
                } else {
                    if (value >= bikeFeatureParts.Count) {
                        currentFeatureIndex = 0;
                    } else if (value < 0) {
                        currentFeatureIndex = bikeFeatureParts.Count - 1;
                    }
                    UpdateFeatureByIndex(currentFeatureIndex);
                }
            }
        }

        public Mode CurrentMode {
            get { return currentMode; }
            set {
                if (value != currentMode) {
                    currentMode = value;
                    UpdateMode();
                }
                else if (value == currentMode && value == Mode.Bikes) {
                    ShowScooterPopUp();
                }
            }
        }

        public void ShowScooterPopUp() {
            scooterPopUp.gameObject.SetActive(!scooterPopUp.gameObject.activeSelf);
        }

        public void DisableScooterPopUp() {
            scooterPopUp.gameObject.SetActive(false);
        }

        void UpdateBikeByIndex(int value) {
            if (currentMode != Mode.Compare)
                HandleBikePosition(0.7f);
        }

        void UpdateFeatureByIndex(int value) {
            currentFeatureIndex = value;
            DisableAllFeatureParts();
            bikeFeatureParts[value].FocusFeature();
        }

        private void Awake() {
            instance = this;
            centerPanel.SetActive(false);
            topPanel.SetActive(false);
            navigationPanel.SetActive(false);
            InstantiateBikes();
            cameraMovement.StartIntro(currentBikeScript.transform, 2, () => {
                bottomHUDManager.ShowColorPanel(currentBikeScript.GetBodyConfigurations());
                centerPanel.SetActive(true);
                topPanel.SetActive(true);
                navigationPanel.SetActive(true);

                //bikeDropdown.gameObject.SetActive(true);
            });

            //bikeDropdown.gameObject.SetActive(false);
            var bikeNames = new List<string>();
            bikes.ForEach(bikes => bikeNames.Add(bikes.bikeInfo.bikeName));
            bottomHUDManager.FeedDropDownOption(bikeNames);
            SetDropDownValue(bikeNames);
        }

        void UpdateMode() {
            switch (currentMode) {
                case Mode.Bikes:
                    //HandleBikePosition(0.2f);
                    cameraMovement.StartIntro(currentBikeScript.transform, 0.5f, () => {
                        bottomHUDManager.ShowColorPanel(currentBikeScript.GetBodyConfigurations());
                        //bikeDropdown.gameObject.SetActive(true);
                    });
                    centerPanel.gameObject.SetActive(true);
                    DisableAllFeatureParts();
                    cameraMovement.GetComponent<Camera>().fieldOfView = 60;
                    navigationPanel.SetActive(true);
                    break;
                case Mode.Features:
                    bikeFeatureParts = currentBikeScript.GetBikeFeatureParts();
                    bottomHUDManager.ShowFeaturePanel(bikeFeatureParts);
                    centerPanel.SetActive(false);
                    navigationPanel.SetActive(true);
                    UpdateFeatureByIndex(0);
                    scooterPopUp.SetActive(false);
                    break;
                case Mode.Compare:
                    bottomHUDManager.ShowComparsion(currentBikeScript);
                    centerPanel.SetActive(false);
                    navigationPanel.SetActive(false);
                    DisableAllFeatureParts();
                    cameraMovement.GetComponent<Camera>().fieldOfView = 60;
                    //bikeDropdown.gameObject.SetActive(false);
                    scooterPopUp.SetActive(false);
                    break;
            }
        }

        public Bike GetBikeByName(string bikeName) {
            return bikes.Find(x => x.bikeInfo.bikeName == bikeName);
        }

        public int GetBikeIndexByName(string bikeName) {
            return bikes.FindIndex(x => x.bikeInfo.bikeName == bikeName);
        }

        public void UpdateCenterPanel(BikeInfo bikeInfo) {
            bikeNameLogo.sprite = bikeInfo.nameLogo;
            bikeMoto.sprite = bikeInfo.bikeMoto;
            BikeListings.sprite = bikeInfo.bikeListing;
        }

        public void DisableAllFeatureParts() {
            bikeFeatureParts.ForEach(x => {
                if (x != null) {
                    x.DisableFocus();
                }
            });
        }

        public void InstantiateBikes() {
            bikes.ForEach(bike => {
                if (bike.bikeInfo.bikeName != "Lite 30") {
                    bikeActiveGameObject.Add(Instantiate(bike, transform));
                    bike.gameObject.SetActive(false);
                }
            });
            HandleBikePosition(0.2f, null, true);
        }

        int GetLeftBikeIndex() {
            if (currentBikeIndex - 1 < 0) {
                return bikeActiveGameObject.Count - 1;
            }
            return currentBikeIndex - 1;
        }

        int GetRightBikeIndex() {
            if (currentBikeIndex + 1 >= bikeActiveGameObject.Count) {
                return 0;
            }
            return currentBikeIndex + 1;
        }

        public void HandleBikePosition(float duration, Action callback = null, bool start = false) {
            navigationPanel.SetActive(false);
            currentBikeScript = bikeActiveGameObject[currentBikeIndex];
            currentBikeScript.gameObject.SetActive(true);
            currentBikeScript.changePosition(parentCenter.transform.position, duration, callback);
            if (!start)
                bottomHUDManager.ShowColorPanel(currentBikeScript.GetBodyConfigurations());
            UpdateCenterPanel(currentBikeScript.bikeInfo);
            bikeLeftIndex = GetLeftBikeIndex();
            bikeActiveGameObject[bikeLeftIndex].changePosition(parentLeft.transform.position, duration, () => {
                bikeActiveGameObject[bikeLeftIndex].gameObject.SetActive(false);
                if (!start)
                    navigationPanel.SetActive(true);
            });
            bikeRightIndex = GetRightBikeIndex();
            bikeActiveGameObject[bikeRightIndex].changePosition(parentRight.transform.position, duration, () => {
                bikeActiveGameObject[bikeRightIndex].gameObject.SetActive(false);
                if (!start)
                    navigationPanel.SetActive(true);
            });
            cameraMovement.UpdateBike(currentBikeScript.transform);
        }

        void SetDropDownValue(List<string> bikeNames) {
            bikeDropdown.AddOptions(bikeNames);
        }

        public void OnBikeDropDownChange(string bikeName) {
            //string bikeName = bikeDropdown.options[bikeDropdown.value].text;
            if (!string.Equals(bikeName, currentBikeScript.bikeInfo.bikeName) && bikeName != "Lite 30") {
                var upcomingBike = bikes.FindIndex(x => x.bikeInfo.bikeName == bikeName);
                var currentBike = bikes.FindIndex(x => x.bikeInfo.bikeName == currentBikeScript.bikeInfo.bikeName);
                if (upcomingBike > currentBike) {
                    bikeActiveGameObject[currentBike].changePosition(parentLeft.transform.position, 0.7f, () => {
                        bikeActiveGameObject[currentBike].gameObject.SetActive(false);
                        bikeActiveGameObject[upcomingBike].changePosition(parentCenter.transform.position, 0.7f, null);
                    });
                } else {
                    bikeActiveGameObject[currentBike].changePosition(parentRight.transform.position, 0.7f, () => {
                        bikeActiveGameObject[currentBike].gameObject.SetActive(false);
                        bikeActiveGameObject[upcomingBike].changePosition(parentCenter.transform.position, 0.7f, null);
                    });
                }
                CurrentBikeIndex = upcomingBike;
            }
        }

        void ChangeBikeByIndex(int index) {
            CurrentBikeIndex = index;
        }
    }
}
