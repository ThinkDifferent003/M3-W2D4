using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bomb : MonoBehaviour
{
    public int damage = 5;
    private void OnTriggerEnter2D(Collider2D other)
    {
        LifeController bomb = other.GetComponent<LifeController>();
        if (bomb != null)
        {
            bomb.TakeDamage(damage);
            Destroy(gameObject);
        }
        
        
    }    
        
   
}
