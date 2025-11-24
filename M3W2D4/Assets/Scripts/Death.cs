using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Death : MonoBehaviour
{
    public void OnTriggerEnter2D(Collider2D other)
    {
        LifeController death = other.GetComponent<LifeController>();
        if (death != null )
        {
            death.Death();
            Destroy(other.gameObject);
        }
    }
}
