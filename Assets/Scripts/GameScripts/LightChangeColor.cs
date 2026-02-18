using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightChangeColor : MonoBehaviour
{
    // Start is called before the first frame update
    Light lt;

    void Start()
    {
        lt = GetComponent<Light>();
    }

    // Update is called once per frame
    void Update()
    {
        lt.color = BackgroundColor.getColor();
    }
}
