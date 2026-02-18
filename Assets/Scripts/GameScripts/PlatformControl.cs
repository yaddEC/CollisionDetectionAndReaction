using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformControl : MonoBehaviour
{
    public float vitesseRotation = 10;
    public float inclinaisonMax= 25;

    public float vitesse= 10;

    public List<GameObject> prefabs;
    public PE_CollisionDetector colDetector;
    Renderer renderer;

    // Start is called before the first frame update
    void Start()
    {
        renderer = transform.GetChild(0).GetComponent<Renderer>();
        StartCoroutine("SpawnPrefab");

    }
    
    // Update is called once per frame
    void Update()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

     
        Vector3 direction = new Vector3(moveX, 0f, moveZ).normalized * vitesse;

        
        float tiltX = moveZ * inclinaisonMax;  
        float tiltZ = -moveX * inclinaisonMax;

        

        Quaternion rotationCible = Quaternion.Euler(tiltX, 0f, tiltZ);
        transform.GetChild(0).transform.rotation = Quaternion.Lerp(
             transform.GetChild(0).transform.rotation,
            rotationCible,
            vitesseRotation * Time.deltaTime
        );
    }

    private IEnumerator SpawnPrefab()
    {
        while (true)
        {
            GameObject prefabChoisi = prefabs[Random.Range(0, prefabs.Count)];

            
            Vector3 positionAleatoire = new Vector3(
                Random.Range(renderer.bounds.min.x, renderer.bounds.max.x),
                30f,
                Random.Range(renderer.bounds.min.z, renderer.bounds.max.z)
            );

            Quaternion rotationAleatoire = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

            GameObject instance = Instantiate(prefabChoisi, positionAleatoire, rotationAleatoire);
            instance.transform.localScale = Vector3.one * Random.Range(0.5f, 1.5f);

            PE_Collider instanceCollider = instance.GetComponent<PE_Collider>();

            

            if (instanceCollider != null) 
            {
                colDetector.addCollider(instanceCollider);
            }
            else
            {
                Debug.Log("PANIK");
            }
    
            yield return new WaitForSeconds(2f);

        }
       
    }


}
