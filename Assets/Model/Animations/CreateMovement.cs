using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CreateMovement : MonoBehaviour
{
    // Start is called before the first frame update
    private Animator play;
    void Start()
    {
        play = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            play.Play("RUN");
        }
        else 
        {
            play.Play("IDLE");
        }
    }
}
