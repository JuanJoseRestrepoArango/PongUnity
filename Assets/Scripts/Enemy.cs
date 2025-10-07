using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView; // No parece necesario para este script, se puede eliminar.
using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Velocidad de movimiento del enemigo.
    public float speed = 3f;

    // Límite de movimiento vertical (aunque no se utiliza en el código actual).
    public float limit = 2f;

    

    // Referencia al objeto "ball" (probablemente el objetivo que el enemigo sigue).
    public Transform ball;

    // Método llamado al inicio del juego.
    void Start()
    {
        // Actualmente no realiza ninguna acción al inicio.
    }

    // Método llamado una vez por frame.
    void Update()
    {
        // Código comentado que implementaba un movimiento basado en dirección:
        // Este bloque calculaba si el enemigo debía moverse hacia arriba, hacia abajo o quedarse quieto
        // dependiendo de la posición de la pelota y los límites establecidos.
        /*
        float direction;

        if (ball.position.y > transform.position.y && transform.position.y <= 2) {
            direction = 1;
        }
        else if(ball.position.y < transform.position.y && transform.position.y >= -2) {  
            direction = -1;
        }
        else
        {
            direction = 0f;
        }

        Vector2 move = new Vector2(0f, direction) * speed * Time.deltaTime;
        transform.Translate(move);
        */

        // Movimiento actual del enemigo:
        // Se calcula una nueva posición en la que el enemigo mantiene su posición en el eje X,
        // pero sigue la posición de la pelota en el eje Y.
        Vector2 position = new Vector2(transform.position.x, ball.position.y);

        // Limita la posición Y para que no exceda los valores definidos por "limit".
        position.y = Mathf.Clamp(position.y, -limit, limit);

        // Se mueve suavemente hacia la posición calculada usando MoveTowards.
        // Esto asegura que el movimiento sea uniforme y controlado por la velocidad.
        transform.position = Vector2.MoveTowards(transform.position, position, speed * Time.deltaTime);
    }
}