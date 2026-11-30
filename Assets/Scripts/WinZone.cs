
using UnityEngine;

public class WinZone : MonoBehaviour
{
    private bool hasWon = false;

    void OnTriggerEnter(Collider other)
    {
        if (hasWon)
            return;

        if (other.CompareTag("Player"))
        {
            hasWon = true;

            Debug.Log("YOU WIN!");

            // We'll add the winning screen here later.
        }
    }
}
