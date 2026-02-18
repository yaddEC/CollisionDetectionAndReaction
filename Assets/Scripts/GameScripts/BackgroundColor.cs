using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BackgroundColor : MonoBehaviour
{
    Renderer renderer;
    float f = 1;
    public static UnityEngine.Color color;
    UnityEngine.Color Aim_color;
    public static float alpha;
    bool LowtoHigh;
    // Start is called before the first frame update
    void Start()
    {
        alpha = 0.7f;
        renderer = GetComponent<Renderer>();
        color = new UnityEngine.Color(1, 1, 0);
        Aim_color = color;
        StartCoroutine("AimColorChange");
        StartCoroutine("ColorChange");
    }

    public static UnityEngine.Color getColor()
    {
        return new UnityEngine.Color(color.r, color.g, color.b, alpha) ;
    }
    // Update is called once per frame
    void Update()
    {


    }
    IEnumerator AimColorChange()
    {
        while (true)
        {
            Aim_color = Random.ColorHSV(0f, 1f, 1f, 1f, 0.5f, 1f);
            yield return new WaitForSeconds(3f);
            
        }
    }
    IEnumerator ColorChange()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.01f);


         



            color = UnityEngine.Color.Lerp(color, Aim_color, Time.deltaTime);

            if (alpha > 0.7f && !LowtoHigh)
            {
                LowtoHigh = true;
                alpha = 0.7f;
            }
            else if (alpha < 0.1f && LowtoHigh)
            {
                LowtoHigh = false;
                alpha = 0.1f;
            }

            if (LowtoHigh)
                alpha -= Time.deltaTime ;
            else
                alpha += Time.deltaTime ;


            renderer.material.SetColor("_Color", new UnityEngine.Color(1,1,1, alpha));
            renderer.material.SetColor("_EmissionColor", new UnityEngine.Color(color.r, color.g, color.b, 1));
          

        }


    }
}
