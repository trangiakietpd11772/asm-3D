using UnityEngine;

public class WaterKill : MonoBehaviour
{
    public float waterHeight = 10f; // cao độ mặt nước

    private TankHealth tankHealth;

    void Start()
    {
        tankHealth = GetComponent<TankHealth>();
    }

    void Update()
    {
        if (transform.position.y <= waterHeight)
        {
            if (tankHealth != null)
                tankHealth.TakeDamage(999); // chết ngay
        }
    }
}
