using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 3f;
    public float leftLimit = -3f;
    public float rightLimit = 3f;

    private bool movingRight = true;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        if (movingRight)
        {
            transform.Translate(Vector2.right * speed * Time.deltaTime);
            if (transform.position.x >= startPos.x + rightLimit)
                movingRight = false;
        }
        else
        {
            transform.Translate(Vector2.left * speed * Time.deltaTime);
            if (transform.position.x <= startPos.x + leftLimit)
                movingRight = true;
        }

        // Lat huong sprite
        transform.localScale = new Vector3(movingRight ? 1 : -1, 1, 1);
    }
}
