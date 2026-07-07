using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using Sam.Bikes;
using System;

namespace Sam.Editor.Bikes {
    [CustomEditor(typeof(Bike))]
    public class BikeCustomEditor : UnityEditor.Editor {
        Bike item;
        public List<string> bikeFeature = new List<string>() {
            "Colors",
            "Rated Power",
            "Peak Power",
            "Range / Charge",
            "Speed",
            "Climbing",
            "Brake System",
            "Seat Height",
            "Dimensions (L X W X H)",
            "Loading Capacity",
            "Tyre",
            "Speedometer",
            "Voltage",
            "Battery",
            "Controller",
            "Charger Specification",
            "Charging Time",
            "Suspension",
            "Ground Clearance",
            "Boot Space",
            "Central Locking System",
            "Anthi Theft Alarm",
            "Keyless Entry",
            "Find my Scooter Function",
            "Geo Fencing Immobilization",
            "Trips",
            "Secure Parking",
            "Tracking and Monitoring",
            "Maintenance / Insurance Reminder",
            "Battery Info",
            "Speed Alerts",
            "Driver Score",
            "Mobile Charging USB Port",
            "Motor Walking Assistance (Front / Reverse Motion)",
            "Side Stand Sensor",
            "Headlight",
            "Backlight",
            "Wheel",
            "Battery Warranty",
            "Motor Warranty",
            "iCAT / ARAI Approved",
            "Mobile App Connectivity",
            "Floor Mat",
            "Brake Lever",
            "Road Side Assistance (RSA)",
            "GPS",
            "Auto Handle lock",
            "Battery lock",
            "Push start On/Off"
        };
        public override void OnInspectorGUI() {
            base.OnInspectorGUI();
            item = (Bike)target;

            if (item.specificationConfigurations.Count == 0) {
                foreach (string featureName in bikeFeature){
                    item.specificationConfigurations.Add(new SpecificationConfiguration {
                        bikeFeature = featureName
                    });
                }
            } else if (item.specificationConfigurations.Count < bikeFeature.Count){
                var diff = item.specificationConfigurations.Count - bikeFeature.Count;
                for (int i = item.specificationConfigurations.Count;  i < bikeFeature.Count;  i++) {
                    item.specificationConfigurations.Add(new SpecificationConfiguration {
                        bikeFeature = bikeFeature[i]
                    });
                }
            }
        }
    }
}
