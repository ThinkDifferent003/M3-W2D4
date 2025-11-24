using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LifeController : MonoBehaviour
{
    public int health;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void TakeDamage(int damage)
    {
        health = health - damage;
        Debug.Log($"Vita di {health}");
        if (health <= 0)
        {
            Debug.Log($"Il giocatore è stato sconfitto");
           
           
        }
    }
    public void TakeHeal(int heal)
    {
        health = health + heal;
        Debug.Log($"La vita è : {health}");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
