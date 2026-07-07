using UnityEngine;
using DG.Tweening;
using System;

namespace Sam.Bikes {
    public class CameraMovement : MonoBehaviour {
        [SerializeField] Bike bike;
        [SerializeField] Ease ease;
        [SerializeField] public Vector3 offset, startPos, startRot,comparePos,compareRot;
        [SerializeField] AnimationCurve curve;
        [SerializeField] float speed, scrollValue, touchOffset;
        internal bool introAnimationCompleted, isTouched, stopTouch;
        [SerializeField] Transform bikeTransfrom;
        Transform target;
        RaycastHit raycastHit;
        [SerializeField] float MinX, MaxX;


        private void Awake() {
            transform.position = startPos;
        }

        public void StartIntro(Transform bikeTransfrom, float speed,Action callback = null) {
            UpdateBike(bikeTransfrom);
            transform.DOMove(bikeTransfrom.position - offset, speed).SetEase(curve).OnComplete(() => {
                introAnimationCompleted = true;
                if(callback != null) {
                    callback.Invoke();
                }
            });
            transform.DORotate(Vector3.zero, speed);
        }

        public void UpdateBike(Transform bikeTransfrom) {
        }

        private void Update() {
            if (introAnimationCompleted) {
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Input.GetMouseButtonDown(0) && Physics.Raycast(ray, out raycastHit) && raycastHit.transform.GetComponent<Bike>() != null && !stopTouch) {
                    isTouched = true;
                }
                if (Input.GetMouseButtonUp(0) && isTouched) {
                    isTouched = false;
                }
            }
        }

        private void FixedUpdate() {
            if (introAnimationCompleted) {
                if (isTouched) {
                    transform.RotateAround(bikeTransfrom.position, transform.up, Input.GetAxis("Mouse X") * speed);
                } else {
                    transform.RotateAround(bikeTransfrom.position, transform.up, Time.deltaTime * 10);
                }
            }
        }
    }
}




/*
scrollValue = Input.GetAxis("Mouse ScrollWheel");
var scrollclamp = Mathf.Clamp(scrollValue, MinX, MaxX);
transform.Translate(Vector3.forward * scrollclamp);
*/