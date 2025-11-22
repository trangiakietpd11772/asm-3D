using UnityEngine;

public class Projectile : MonoBehaviour 
{
    public float speed = 25f;
    public int damage = 1; // mỗi viên đạn gây 1 damage
    public float lifetime = 6f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.position += transform.forward * speed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Gây damage nếu chạm Zombie
        if (other.CompareTag("Zombie"))
        {
            ZombieAI zombie = other.GetComponent<ZombieAI>();
            if (zombie != null)
                zombie.TakeDamage(damage);

            Destroy(gameObject);
        }

        // Hủy đạn nếu chạm Map hoặc vật cản khác
        else if (other.CompareTag("Map"))
        {
            Destroy(gameObject);
        }
    }
}
