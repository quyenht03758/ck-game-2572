using UnityEngine;
using System.Collections;

public class FallingPlatform : MonoBehaviour
{
    public float fallDelay = 1f;
    public float destroyDelay = 3f;

    private bool triggered = false;

    void OnCollisionEnter2D(Collision2D col)
    {
        if ((col.gameObject.name == "Player" || col.gameObject.CompareTag("Player")) && !triggered)
        {
            triggered = true;
            StartCoroutine(Fall());
        }
    }

    IEnumerator Fall()
    {
        yield return new WaitForSeconds(fallDelay);

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb == null) rb = gameObject.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;

        Destroy(gameObject, destroyDelay);
    }
}
