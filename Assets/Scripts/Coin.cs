using UnityEngine;

/// <summary>
/// A coin dropped by an enemy. The player picks it up by walking into it.
/// Used by two prefabs: a basic coin and a variant worth more points.
/// </summary>
public class Coin : MonoBehaviour
{
    [SerializeField] private int value = 1;             
    [SerializeField] private float rotationSpeed = 120f; 
    [SerializeField] private string pickupTag;

    void Update()
    {
        // TODO: Spin the coin around its y axis using the rotationSpeed variable.
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }

    /// <summary>
    /// How much score this coin is worth. The player reads this on pickup.
    /// </summary>
    public int GetValue()
    {
        // TODO: Return this coin's value instead of 0.
        return value;
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag(pickupTag))
        {
            GameManager.GetInstance().AddScore(value);
            Destroy(gameObject);
        }
    }
}
