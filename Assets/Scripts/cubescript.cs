using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class cubescript : MonoBehaviour
{
    public TextMeshPro promptText;
    public Transform gun;  

    void Start()
    {
        promptText.gameObject.SetActive(false);
    }

    void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(gun.position, gun.forward, out hit, 10f))
        {
            if (hit.transform.gameObject == this.gameObject)
            {
                promptText.gameObject.SetActive(true);
            }
            else
            {
                promptText.gameObject.SetActive(false);
            }
        }
        else
        {
            promptText.gameObject.SetActive(false);
        }
    }
}
