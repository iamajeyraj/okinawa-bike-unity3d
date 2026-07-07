using System.Collections.Generic;
using UnityEngine;

namespace Sam.Bikes {
    public enum Mode {
        Bikes,
        Features,
        Compare,
        Colors
    }

    public enum BikeFeature {
        Battery,
        Motor,
        Suspension,
        Speed,
        Dimensions,
        ChargingTime,
        BrakeSystem,
        Tyre,
        Range,
        BootSpace,
        GroundClearance
    }

    [System.Serializable]
    public class MaterialConfiguration {
        [SerializeField] internal Material material;
        [SerializeField] internal List<Color> colors;
    }

    [System.Serializable]
    public class BodyConfiguration {
        [SerializeField] internal Material material;
        [SerializeField] internal List<Variant> variants;
    }

    [System.Serializable]
    public class Variant {
        [SerializeField] internal string variantName;
        [SerializeField] internal Sprite thumbnail;
        [SerializeField] internal Color color;
    }

    [System.Serializable]
    public class CameraPositionConfiguration {
        [SerializeField] public Vector3 position;
        [SerializeField] public Quaternion rotation;
        [SerializeField] public Vector3 rotationEuler;
    }

    [System.Serializable]
    public class SpecificationConfiguration {
        [SerializeField] public string bikeFeature;
        [SerializeField] public string Value;
    }

    [System.Serializable]
    public class BikeInfo {
        [SerializeField] internal string bikeName;
        [SerializeField] internal Sprite bikeImage;
        [SerializeField] internal Sprite nameLogo;
        [SerializeField] internal Sprite bikeMoto;
        [SerializeField] internal Sprite bikeListing;
    }
}

