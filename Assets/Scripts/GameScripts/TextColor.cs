using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextColor : MonoBehaviour
{
    TextMeshProUGUI textMeshPro;
    public static int score;
    void Start()
    {
        score = 0;
        textMeshPro= gameObject.GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        UnityEngine.Color color = BackgroundColor.getColor();
        textMeshPro.text =  score + " " ;
        textMeshPro.color = Color.Lerp(color, Color.black, color.a);
    }
}
