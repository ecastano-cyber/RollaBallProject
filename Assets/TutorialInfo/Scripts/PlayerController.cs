using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using System.Runtime.CompilerServices;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    private Vector2 movementVector;
    private float movementX;
    private float movementY;
    //private float scale = 13f;
    public float speed = 10f;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;
    private int count;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        count = 0;

        SetCountText();

        winTextObject.SetActive(false);

    }

    void OnMove(InputValue movementValue)
    {
        movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;

    }

    // Update is called once per frame
    //void Update()
    private void FixedUpdate()
    {
        Vector3 force = new Vector3(movementX, 0.0f, movementY);

        rb.AddForce(force * speed);

    }
    void OnTriggerEnter(Collider other)

    {
        if (other.gameObject.CompareTag("Pickup"))
        {

            other.gameObject.SetActive(false);

            count = count + 1;
            SetCountText();
        }
    }
    void SetCountText()

    {
        countText.text = "Count: " + count.ToString();

        if (count >= 12)
        {
            winTextObject.SetActive(true);
        }
    }
}



