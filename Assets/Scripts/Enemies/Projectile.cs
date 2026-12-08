using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] float speed = 30f;
    [SerializeField] GameObject projectileHitVFX;
    [SerializeField] float lifetime = 6f;
    Rigidbody rb;
    int damage;

    void Awake() { rb = GetComponent<Rigidbody>(); }

    void Start()
    {
        if (rb) rb.linearVelocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    public void Init(int damage) { this.damage = Mathf.Max(0, damage); }

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth playerHealth = other.GetComponentInParent<PlayerHealth>();
        if (playerHealth) playerHealth.TakeDamage(damage);
        if (projectileHitVFX) Instantiate(projectileHitVFX, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
