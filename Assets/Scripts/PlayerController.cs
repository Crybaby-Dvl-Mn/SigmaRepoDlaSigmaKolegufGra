using UnityEngine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    [RequireComponent(typeof(CharacterController))]
    public float speed = 5.0f;
    private CharacterController controller;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(horizontal, 0, vertical);
        move = transform.TransformDirection(move);

        controller .Move(move * speed * Time.deltaTime);
    }
}
