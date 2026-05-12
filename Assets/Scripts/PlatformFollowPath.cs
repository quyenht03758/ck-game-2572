using UnityEngine;

public class PlatformFollowPath : MonoBehaviour
{
    public PathDefinition path;
    public float MoveSpeed = 2f;

    private Transform _TargetPoint;
    private Rigidbody2D rb;

    void Start()
    {
        if (path == null) return;
        // Dung Rigidbody2D de di chuyen dam bao collision van hoat dong
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;

        _TargetPoint = path.getPointAt(0);
    }

    void FixedUpdate()
    {
        if (path == null || _TargetPoint == null) return;

        // Di chuyen bang MovePosition de dam bao collision callbacks hoat dong
        Vector2 newPos = Vector2.MoveTowards(
            rb.position, _TargetPoint.position, MoveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(newPos);

        float Distance = Vector2.Distance(rb.position, _TargetPoint.position);
        if (Distance <= 0.1f)
        {
            _TargetPoint = path.getNextPoint();
        }
    }

    // Khong su dung SetParent de tranh loi vat ly giut giut va bien mat
    // Rigidbody2D.MovePosition() cua platform se tu dong mang Player theo nho ma sat.
}
