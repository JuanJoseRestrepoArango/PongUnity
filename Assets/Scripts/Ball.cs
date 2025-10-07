using System.Collections; // Necesario para usar Coroutines (aunque no se usa aquí).
using System.Collections.Generic; // Necesario para usar colecciones genéricas como List<T> o Dictionary<T> (aunque no se usa aquí).
using JetBrains.Annotations; // Este 'using' no es esencial para el código de Unity, pero es común en proyectos que usan el editor de código Rider para anotaciones.
using UnityEngine; // ¡El namespace esencial! Da acceso a todas las clases y funciones de Unity.

// Define una clase llamada 'Ball' (Pelota) que hereda de 'MonoBehaviour'.
// 'MonoBehaviour' permite que el script se adjunte a un GameObject y use los ciclos de vida de Unity (Start, Update, etc.).
public class Ball : MonoBehaviour
{
    // Una variable pública que define la velocidad de la pelota.
    // 'public' la hace visible y editable en el Inspector de Unity.
    public float speed = 5f;

    public float delay = 2f;

    public bool isMoving = false;

    // Un vector 2D público que almacena la dirección actual de movimiento de la pelota.
    // 'public' para debugging o si otro script necesita leer/modificar la dirección.
    public Vector2 direction;

    // Start se llama una vez al inicio, antes del primer frame, cuando el script está habilitado.
    void Start()
    {
        // Genera un valor aleatorio 'y' para la componente vertical inicial de la dirección.
        // Esto asegura que la pelota no se mueva siempre en línea recta horizontal.
        StartCoroutine(BallStart());
    }

    // Update se llama una vez por frame. Es donde se maneja la lógica de movimiento constante.
    void Update()
    {
        // Mueve el GameObject (la pelota) en el espacio:
        // 1. 'transform.Translate' mueve el objeto relativo a su posición actual.
        // 2. Multiplica la 'direction' por 'speed' (magnitud constante de movimiento).
        // 3. Multiplica por 'Time.deltaTime' para hacer el movimiento independiente de la tasa de frames (Frame-Rate Independent Movement).
        if(!isMoving) return;
        transform.Translate(direction * speed * Time.deltaTime);
    }

    // Se llama cuando el Collider 2D de este objeto (la pelota) entra en contacto con otro Collider 2D (con 'Is Trigger' activado).
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // ----------------------------------------------------
        // Lógica de rebote contra los límites superior/inferior
        // ----------------------------------------------------
        if (collision.CompareTag("LimitTop") || collision.CompareTag("LimitBottom"))
        {
            // Invierte la componente vertical 'y' de la dirección.
            // Esto simula un rebote perfecto en el eje horizontal. La componente 'x' se mantiene igual.
            direction = new Vector2(direction.x, -direction.y);
        }

        // ----------------------------------------------------
        // Lógica de rebote contra el jugador (paleta)
        // ----------------------------------------------------
        if (collision.CompareTag("Player"))
        {
            // 1. Calcula la posición relativa de la pelota en la paleta del jugador.
            //    - Se calcula la diferencia entre la posición 'y' de la pelota y el centro de la paleta.
            //    - Se divide por la mitad de la altura de la paleta (collision.bounds.size.y / 2f).
            //    - El resultado es un valor entre -1 (abajo de la paleta) y 1 (arriba de la paleta).
            float y = (transform.position.y - collision.gameObject.transform.position.y) / (collision.bounds.size.y / 2f);

            // 2. Establece la nueva dirección:
            //    - Invierte la componente 'x' (rebota horizontalmente).
            //    - Usa el valor 'y' calculado para darle un ángulo:
            //      - Si 'y' es positivo, la pelota va hacia arriba.
            //      - Si 'y' es negativo, la pelota va hacia abajo.
            //    - '.normalized' asegura que el vector tenga una magnitud de 1, manteniendo la velocidad constante.
            direction = new Vector2(-direction.x, y).normalized;
            speed += 0.2f;
        }


        if (collision.CompareTag("GoalPlayer"))
        {

            StartCoroutine(BallStart());
            GameManager.instance.IncreaseEnemyPoints();
        }
        if (collision.CompareTag("GoalEnemy"))
        {

            StartCoroutine(BallStart());
            GameManager.instance.IncreasePlayerPoints();
        }


    }

    IEnumerator BallStart() {
        isMoving = false;
        transform.position = Vector2.zero;
        float y = Random.Range(-0.6f, 0.6f);
        direction = new Vector2(Random.value < 0.5f ? -1f : 1f, y).normalized;
        yield return new WaitForSeconds(delay);
        isMoving = true;
    }
}