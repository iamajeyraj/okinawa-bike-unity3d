using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MiddleComparisonCard : MonoBehaviour {
    [SerializeField] Text text;

    public void UpdateText(string word) {
        text = GetComponentInChildren<Text>();
        text.text = word;
    }
}
