using UnityEngine;
using DG.Tweening;

namespace Sam.Bikes {
    public class BikeFeatureParts : MonoBehaviour {
        [SerializeField] internal string featureName;
        [SerializeField] internal Sprite featurePhoto,featureDescription;
        [SerializeField] public CameraPositionConfiguration camPos;
        [SerializeField] GameObject supportingGO;
        [SerializeField] GameObject obstructionGo,extraObstructionGo;
        CameraMovement cameraMovement;
        [SerializeField] int cameraField = 60;

        private void Awake() {
            supportingGO.SetActive(false);
            if (obstructionGo != null){
                obstructionGo.SetActive(true);
            }
        }

        public void FocusFeature() {
            cameraMovement = FindObjectOfType<CameraMovement>();
            cameraMovement.GetComponent<Camera>().fieldOfView = cameraField;
            cameraMovement.introAnimationCompleted = false;
            cameraMovement.transform.DOMove(camPos.position,1f);
            cameraMovement.transform.DORotateQuaternion(camPos.rotation, 1f);
            var spriteRenderer = supportingGO.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = featureDescription;
            supportingGO.SetActive(true);
            if (obstructionGo != null){
                obstructionGo.SetActive(false);
            }
            if(extraObstructionGo != null) {
                extraObstructionGo.SetActive(false);
            }
        }

        public void DisableFocus()
        {
            supportingGO.SetActive(false);
            if (obstructionGo != null){
                obstructionGo.SetActive(true);
            }
            if (extraObstructionGo != null) {
                extraObstructionGo.SetActive(true);
            }
        }
    }
}
