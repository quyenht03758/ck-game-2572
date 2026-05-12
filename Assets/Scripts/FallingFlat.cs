using UnityEngine;
using System.Collections;

public class FallingFlat : MonoBehaviour
{
    public float timedelay;
    private Rigidbody2D body;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
    }

    void OnCollisionEnter2D(Collision2D target)
    {
        if (target.gameObject.tag == "player")
        {
            StartCoroutine(Falling());
        }
    }

    IEnumerator Falling()
    {
        yield return new WaitForSeconds(timedelay);
        body.bodyType = RigidbodyType2D.Dynamic;
        body.constraints = RigidbodyConstraints2D.FreezeRotation;
    }
}
