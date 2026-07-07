using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Sam.Bikes;

namespace Sam.Editor.Bikes
{
    [CustomEditor(typeof(BikeFeatureParts))]
    public class BikeFeatureEditor : UnityEditor.Editor {
        BikeFeatureParts item;
        public override void OnInspectorGUI()
        {
            base.OnInspectorGUI();
            item = (BikeFeatureParts)target;
            if (GUILayout.Button("Get Current transfrom"))
            {
                item.camPos.position = Camera.main.transform.position;
                item.camPos.rotation = Camera.main.transform.rotation;
                item.camPos.rotationEuler = Camera.main.transform.rotation.eulerAngles;
            }

            if (GUILayout.Button("Get Camera Here"))
            {
                Camera cam = GameObject.FindObjectOfType<Camera>();
                cam.transform.position = item.camPos.position;
                cam.transform.rotation = item.camPos.rotation;
            }
        }
    }
}
