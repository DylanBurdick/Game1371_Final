using UnityEngine;

/// <summary>
/// Fired by the player. Is launched forward once with a force, damages enemies,
/// ignores the player and coins, and is destroyed when it hits anything else
/// or when its lifetime runs out.
/// </summary>
public class Projectile : MonoBehaviour
{
    [SerializeField] private float launchForce = 15f;
    [SerializeField] private float lifetime = 3f;
    [SerializeField] private int damage = 1;
    [SerializeField] private string targetTag;
    private Rigidbody rb;

    void Start()
    {
        // TODO: Launch the projectile forward one time using its Rigidbody and the launchForce variable.
        //       Hint: AddForce takes a ForceMode. Pick one that sets the speed instantly
        //       instead of pushing gradually over time.
        rb = GetComponent<Rigidbody>();
        rb.AddForce(transform.forward * launchForce, ForceMode.Impulse);

        // TODO: Make the projectile ignore the player's collider.
        //       Hint: Physics has a method that turns off collisions between two specific colliders.

        // TODO: Destroy the projectile once the lifetime variable runs out.
    }

    private void OnCollisionEnter(Collision collision)
    {
        // TODO: When the projectile hits an enemy, damage it using the damage variable.
        //       Hint: Coins use trigger colliders, so they never call OnCollisionEnter.

        // TODO: Destroy the projectile when it hits anything.
        if (collision.gameObject.CompareTag(targetTag))
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            enemy.TakeHit(damage);
            Destroy(gameObject);
        }
    }
}
