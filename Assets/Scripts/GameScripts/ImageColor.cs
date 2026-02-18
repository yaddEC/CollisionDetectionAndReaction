using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageColor : MonoBehaviour
{
    RawImage image;
    void Start()
    {
        image = GetComponent<RawImage>();
    }

    // Update is called once per frame
    void Update()
    {
        UnityEngine.Color color = BackgroundColor.getColor();
        image.color = new UnityEngine.Color(1- color.a, 1- color.a,  1 - color.a, 1-color.a );

        image.material.SetColor("_EmissionColor", Color.Lerp( color, Color.black, color.a));
    }
}
