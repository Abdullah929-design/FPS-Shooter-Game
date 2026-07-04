using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class fpcontroller : MonoBehaviour
{
    // Start is called before the first frame update
    public CharacterController cc;
    public float walkspeed = 5f;
    public float jump=5f;
    public float runspeed=10f;
    public float gravity = 10f;
    public float lookspeed = 2f;
    public float looklimitX = 45f;
    Vector3 moverdirection=Vector3.zero;
    public bool canMove = true;
    float rotate = 0f;
    public Camera cam;
    public Animator anim;

    void Start()
    {
        anim=GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        bool isRunning = Input.GetKey(KeyCode.Space);
        float x = Input.GetAxis("Horizontal");
        float y = Input.GetAxis("Vertical");
        float moveX = canMove ? (isRunning ? runspeed : walkspeed)*x: 0;
        float moveZ = canMove ? (isRunning ? runspeed : walkspeed) * y: 0;
        Vector3 forward = transform.TransformDirection(Vector3.forward);
        //forward means movement will always be along z axis like in (0,0,1)
        Vector3 right = transform.TransformDirection(Vector3.right);
        //right means movement will always be along x axis like in (1,0,0)
        moverdirection = (forward * moveZ) + (right * moveX);

        //jump
        if (Input.GetButton("Jump") && canMove && cc.isGrounded)
        {
            moverdirection.y = jump;
        }
        else 
        {
            moverdirection.y = 0;
        }
        if (!cc.isGrounded) 
        {
            moverdirection.y -= gravity * Time.deltaTime;
        }
        cc.Move(moverdirection * Time.deltaTime);

        //checking if x and y are zero than player would be still and idle
        if (x != 0 || y != 0)
        {
            anim.Play("RUN");
        }
        else
        {
            anim.Play("IDLE");
        }
        //value on x axis will move camera on y axis
        rotate += Input.GetAxis("Mouse Y") * lookspeed;
        rotate = Mathf.Clamp(rotate, -looklimitX, looklimitX);
        cam.transform.localRotation = Quaternion.Euler(rotate, 0, 0);

        //value on y axis will move camera on x axis but you need to move body too so you wont use cam.transofrm.position
        float y1 = Input.GetAxis("Mouse X") * lookspeed;
        transform.rotation *= Quaternion.Euler(0, y1, 0);

    }
}
