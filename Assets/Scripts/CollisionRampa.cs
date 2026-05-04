using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionRampa : MonoBehaviour
{
void OnCollisionEnter(Collision col)
    {   
        if(col.gameObject.CompareTag("Pickable"))
        {
            Debug.Log("Hubo colision con un Pickable");
            Destroy(col.gameObject);
        }
    }
}
