using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SideComparisonCard : MonoBehaviour {

    [SerializeField] Text text;

    public void UpdateText(string word,bool alignleft) {
        text = GetComponentInChildren<Text>();
        text.text = word;
        text.alignment = alignleft ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight;
    }
}
