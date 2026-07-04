using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class enemyscript : MonoBehaviour
{
    
    public int health = 20;
    public Animator anim;
    // Start is called before the first frame update
    private void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void DamageEnemy(int amount) 
    {
        health -= amount;
    }

    // Update is called once per frame
    void Update()
    {
        if (health <= 0) 
        {
            anim.Play("DIED");
            StartCoroutine("playanim");
            
        }
    }

    private IEnumerator playanim () 
    {
        yield return new WaitForSeconds(4f);
        Destroy(gameObject);
    }
}
