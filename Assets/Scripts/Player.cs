using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Player : MonoBehaviour
{
    public Camera cameraPlayer;
    public float  movementSpeed = 10f;

    Rigidbody2D rb;

    float movement;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (IsLose())
        {
            GameOver();
            UnityEditor.EditorApplication.isPlaying = false;
        }
        else
        {
            movement = Input.GetAxis("Horizontal") * movementSpeed;
        }
    }

    void FixedUpdate()
    {
        Vector2 velocity = rb.velocity;
        velocity.x = movement;
        rb.velocity = velocity;
    }
    private void GameOver()
    {
        Debug.Log("You lose!");
    }
    private bool IsLose()
    {
        return Mathf.Abs(this.transform.position.y - cameraPlayer.transform.position.y) > cameraPlayer.orthographicSize;
    }
}
