using UnityEngine;

public class Coin : MonoBehaviour
{
    private void Start()
    {
        // Coin visual is destroyed 0.5 seconds after spawning
        Destroy(gameObject, 0.5f);
    }
}
