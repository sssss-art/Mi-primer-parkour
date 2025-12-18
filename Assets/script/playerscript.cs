using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerscript : MonoBehaviour
{
    private float speed = 15f;
    public float Minspeed = 15f;
    public float Maxspeed = 25f;

    public float Jumpforce = 2f;
    //camara
    public float Sensibility = 2f;
    public float LimiteX = 45;
    public Transform cam;

    private float rotationX;
    private float rotationY;

    public bool IsGrounded;
    private bool IsWin;

    private Rigidbody rb;
    // spawnpoint
    public Transform SpawnPoint;

    //AUDIO
    public AudioSource source;
    public AudioClip jumpSound;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        source = GetComponent<AudioSource>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        //MOVIMIENTO
        if (!IsWin && !UiManager.Inst.Pause)
        {
            float x = Input.GetAxis("Horizontal");
            float y = Input.GetAxis("Vertical");

            if (Input.GetKey(KeyCode.LeftShift))
            {
                speed = Maxspeed;

            }
            else
            {
                speed = Minspeed;
            }


            if (Input.GetKeyDown(KeyCode.Space))
            {
                Jump();
            }

            transform.Translate(new Vector3(x, 0, y) * Time.deltaTime * speed);

            //Camara
            rotationX += -Input.GetAxis("Mouse Y") * Sensibility;
            rotationX = Mathf.Clamp(rotationX, -LimiteX, LimiteX);

            cam.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * Sensibility, 0);

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                UiManager.Inst.ShowPauseScreen();
            }


        }
    }

    public void Jump()
    {
        if (IsGrounded)
        {
            rb.AddForce(new Vector3(0, Jumpforce, 0), ForceMode.Impulse);
            source.PlayOneShot(jumpSound);
        }

    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            IsGrounded = true;
        }

        if (collision.gameObject.tag == "DeathZone")
        {
            transform.position = SpawnPoint.position;
        }

        if (collision.gameObject.tag == "End" && !IsWin)
        {
            UiManager.Inst.ShowWinScreen();
            IsWin = true;
        }
    }

    public void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            IsGrounded = false;
        }
    }
}
