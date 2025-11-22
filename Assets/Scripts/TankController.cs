using UnityEngine;
using UnityEngine.InputSystem; // InputValue

[RequireComponent(typeof(Rigidbody))]
public class TankController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float turnSpeed = 120f;

    [Header("Shooting Settings")]
    public Transform muzzle;
    public GameObject projectilePrefab;
    public float projectileSpeed = 25f;
    public float fireRate = 0.5f;
    public AudioSource shootAudio;    // <-- âm thanh bắn

    Rigidbody rb;
    Vector2 moveInput = Vector2.zero;
    float lastFireTime = -999f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // --- Movement Input ---
    void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    // --- Fire Input ---
    void OnFire(InputValue value)
    {
        if (value.isPressed)
        {
            TryFire();
        }
    }

    void TryFire()
    {
        // Kiểm tra cooldown
        if (Time.time - lastFireTime < fireRate) return;
        lastFireTime = Time.time;

        // Thực sự bắn đạn
        FireProjectile();
    }

    void FireProjectile()
    {
        if (projectilePrefab == null || muzzle == null) return;

        GameObject p = Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);
        Rigidbody prb = p.GetComponent<Rigidbody>();
        if (prb != null)
        {
            prb.linearVelocity = muzzle.forward * projectileSpeed;
            prb.linearDamping = 0f;
            prb.angularDamping = 0f;
            prb.useGravity = false; // nếu muốn bắn thẳng
        }

        if (shootAudio != null)
            shootAudio.Play();

        if (p.GetComponent<BulletCollision>() == null)
            p.AddComponent<BulletCollision>();

        Destroy(p, 6f);
    }



    void FixedUpdate()
    {
        float forward = moveInput.y;
        float turn = moveInput.x;

        Vector3 move = transform.forward * forward * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);

        Quaternion rot = Quaternion.Euler(0f, turn * turnSpeed * Time.fixedDeltaTime, 0f);
        rb.MoveRotation(rb.rotation * rot);
    }
}

// --- Đạn biến mất khi chạm vật ---
public class BulletCollision : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }

    void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
    }
}
