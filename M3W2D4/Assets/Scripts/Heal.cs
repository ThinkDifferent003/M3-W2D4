using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Heal : MonoBehaviour
{
    public int healAmount = 3;

    public void OnTriggerEnter2D(Collider2D other)
    {
        LifeController heal = other.GetComponent<LifeController>();
        if (heal != null )
        {
             heal.TakeHeal(healAmount);
             Destroy(gameObject);
        }
    }  
}
