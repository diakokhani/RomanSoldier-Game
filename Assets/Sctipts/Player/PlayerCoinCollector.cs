
using UnityEngine;

public class PlayerCoinCollector : MonoBehaviour
{
    Player player;
    [SerializeField] GameObject CoinCollected;
    [SerializeField] LevelExit levelExit;

    private int totalCoins;
    private int collectedCoins;

    private void Start()
    {
        player = GetComponent<Player>();

        // Count all coins in the level
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;

        // If there are no coins, open the exit
        if (totalCoins == 0)
        {
            levelExit.OpenGet();
        }
    }

    void CreateCollectFX(Vector3 position)
    {
        Instantiate(CoinCollected, position, Quaternion.identity);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            CreateCollectFX(other.transform.position + Vector3.up * 0.7f);

            Destroy(other.gameObject);

            collectedCoins++;

            player.CoinCollected.Invoke();

            // Open exit when all coins are collected
            if (collectedCoins >= totalCoins)
            {
                levelExit.OpenGet();
            }
        }
    }
}
