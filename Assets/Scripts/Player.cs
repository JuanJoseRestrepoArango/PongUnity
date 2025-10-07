using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float velocity = 3f;// al ser publico lo puedo modificar desde la interfaz y depues del testeo lo cambio a privado
    public float limit = 2.5f;
    public float direction;
    // Start is called before the first frame update
    void Start()
    {
        direction = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        movement();
    }

    void movement()
    {

        direction = 0f;
        if (Input.GetKey(KeyCode.W) && transform.position.y <= 2f) {
            direction = 1f;
        }


        if (Input.GetKey(KeyCode.S) && transform.position.y >= -2f)
        {
            direction = -1f;
        }

        

        Vector2 move = new Vector2(0f, direction) * velocity * Time.deltaTime;
        transform.Translate(move);

    }
}
