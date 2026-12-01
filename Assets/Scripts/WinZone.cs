
using UnityEngine;

public class WinZone : MonoBehaviour
{
    private bool hasWon = false;

    public GameUIManager gameUIManager;

    void OnTriggerEnter(Collider other)
    {
        if (hasWon)
            return;

        if (other.CompareTag("Player"))
        {
            hasWon = true;

            Debug.Log("YOU WIN!");

            if (gameUIManager != null)
            {
                gameUIManager.ShowWin();
            }

            // We'll add the winning screen here later.
        }
    }
}
