using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
public class ZombieAI : MonoBehaviour
{
    [Header("Stats")]
    public int health = 2;
    public float attackRange = 1.5f;
    public int attackDamage = 1;
    public float attackCooldown = 1f;

    [Header("Audio")]
    public AudioClip attackClip;
    public AudioClip groanClip;

    [Header("Groan Settings")]
    public float groanInterval = 5f;
    public float groanMaxDistance = 10f;

    [Header("Knockback")]
    public float knockbackForce = 5f;
    public float dieDelay = 3f;

    private Transform target;
    private NavMeshAgent agent;
    private Animator animator;
    private AudioSource audioSource;

    private bool isDead = false;
    private float lastAttackTime = 0f;
    private float lastGroanTime = 0f;

    private KillCounter killCounter; // tham chiếu kill counter

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            target = player.transform;

        killCounter = FindObjectOfType<KillCounter>();
    }

    void Update()
    {
        if (isDead || target == null) return;

        float distance = Vector3.Distance(transform.position, target.position);

        // --- Groan ---
        if (Time.time - lastGroanTime >= groanInterval && distance <= groanMaxDistance)
        {
            if (groanClip != null)
                audioSource.PlayOneShot(groanClip);
            lastGroanTime = Time.time;
        }

        // --- Di chuyển / tấn công ---
        if (distance > attackRange)
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);
            animator.SetBool("IsWalking", true);
            animator.SetBool("IsAttacking", false);
        }
        else
        {
            agent.isStopped = true;
            animator.SetBool("IsWalking", false);

            if (Time.time - lastAttackTime >= attackCooldown)
            {
                Attack();
                lastAttackTime = Time.time;
            }
        }
    }

    void Attack()
    {
        animator.SetTrigger("Attack");
        if (attackClip != null)
            audioSource.PlayOneShot(attackClip);

        var hp = target.GetComponent<TankHealth>();
        if (hp != null)
            hp.TakeDamage(attackDamage);
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;

        health -= amount;
        if (health <= 0)
            Die();
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        // dừng di chuyển
        agent.isStopped = true;

        // trigger animation chết
        animator.SetTrigger("Die");

        // knockback bằng Rigidbody
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = false; // cho Rigidbody can thiệp
            Vector3 knockbackDir = -transform.forward + Vector3.up * 0.5f;
            rb.AddForce(knockbackDir * knockbackForce, ForceMode.Impulse);
        }

        // cộng kill
        if (killCounter != null)
            killCounter.AddKill();

        // destroy sau delay
        Destroy(gameObject, dieDelay);
    }
}
