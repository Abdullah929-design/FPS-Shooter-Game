using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class shooting : MonoBehaviour
{
    public float targetdistance=0;
    int alloweddistance=5;
    int damageamount = 5;
    public ammunitionscript ammo;
    public Animator[] crosshairanimators;
    public AudioSource gunsound;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            if (ammo.currentAmmo <= 0) return; // here i am blocking shooting if current ammo is less or equal to 0

            ammo.Shoot();
            Playcrosshairanimation();
            gunsound.Play();


            RaycastHit hit;
            //in hit we will have the distance information
            Debug.DrawRay(transform.position, transform.forward * 15, Color.red,2f);

            if (Physics.Raycast(transform.position, transform.forward, out hit))
            {
                targetdistance=hit.distance;
                //value from object to fisrt collider

                if (targetdistance < alloweddistance) 
                {
                    hit.transform.SendMessage("DamageEnemy", damageamount, SendMessageOptions.DontRequireReceiver);
                }
            }
        }
    }
    void Playcrosshairanimation()
    {
        foreach (Animator anim in crosshairanimators)
        {
            anim.enabled = true;
            anim.Play(0, -1, 0f);
        }
    }
}
