using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coins : MonoBehaviour
{
    public int coins = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        CoinsHandler handler = other.GetComponent<CoinsHandler>();
        if (handler != null)
        {
            handler.coins += coins;
            Debug.Log($"Monete attuali : {handler.coins}");
            Destroy(gameObject);
        }
       
        
    }
}
