using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class doorscript : MonoBehaviour
{
    public Animator dooranimator;  
    private bool ismyplayernearby = false;
    public GameObject door;

    void Start()
    {
        dooranimator.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (ismyplayernearby)
            {
                dooranimator.enabled = !dooranimator.enabled;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
         if (other.CompareTag("Player"))
        {
            ismyplayernearby = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ismyplayernearby = false;
            dooranimator.enabled = false;
            dooranimator.gameObject.transform.position = new Vector3(8.09f, dooranimator.gameObject.transform.position.y, dooranimator.gameObject.transform.position.z);
        }
    }
}
