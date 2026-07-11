using UnityEngine;


public class Chest : MonoBehaviour {
    [SerializeField] private GameObject coins;
    [SerializeField] private GameObject gems;
    [SerializeField] private GameObject hearts;
    [SerializeField] private GameObject sword;
    [SerializeField] private GameObject shield;
    [SerializeField] private Sprite openChestSprite;

    [SerializeField] private int maxCoins = 11;
    [SerializeField] private int maxGems = 6;
    [SerializeField] private int maxHearts = 3;
    [SerializeField] private int maxSwords = 2;
    [SerializeField] private int maxShields = 2;

    private bool range = false;
    private bool open = true;

    void Update() {
        if (Input.GetKeyDown(KeyCode.E) && range && open) {
            gameObject.GetComponent<SpriteRenderer>().sprite = openChestSprite;
            generar();
            open = false;
        }
    }

    public void generar() {
        int numCoins = Random.Range(1, maxCoins);
        int numGems = Random.Range(1, maxGems);
        int numHearts = Random.Range(1, maxHearts);
        int numSwords = Random.Range(0, maxSwords);
        int numShields = Random.Range(0, maxShields);

        for (int i = 0; i < numCoins; i++) {
            Instantiate(coins, new Vector3(gameObject.transform.position.x -1.0f, gameObject.transform.position.y + 3.0f, gameObject.transform.position.z), Quaternion.identity);
        }

        for (int i = 0; i < numGems; i++) {
            Instantiate(gems, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 3.0f, gameObject.transform.position.z), Quaternion.identity);
        }

        for (int i = 0; i < numHearts; i++) {
            Instantiate(hearts, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 3.0f, gameObject.transform.position.z), Quaternion.identity);
        }

        for (int i = 0; i < numSwords; i++) {
            Instantiate(sword, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 3.0f, gameObject.transform.position.z), Quaternion.identity);
        }

        for (int i = 0; i < numSwords; i++) {
            Instantiate(shield, new Vector3(gameObject.transform.position.x, gameObject.transform.position.y + 3.0f, gameObject.transform.position.z), Quaternion.identity);
        }

    }

    void OnTriggerEnter2D(Collider2D collision) {
        if (collision.gameObject.CompareTag("Player")) {
            range = true;
        }
    }

    public void openChest() {
        if (open) {
            gameObject.GetComponent<SpriteRenderer>().sprite = openChestSprite;
            generar();
            open = false;
        }
    }
}
