using UnityEngine;

public class spawnScript : MonoBehaviour
{
    public GameObject pipa;
    public float spawnDelay = 2f;

    private float timer;
    private bool usingSceneTemplate;

    void Start()
    {
        GameManager.ResetGameState();
        timer = spawnDelay;

        if (pipa != null && pipa.scene.IsValid())
        {
            usingSceneTemplate = true;
            pipa.SetActive(false);
        }
    }

    void Update()
    {
        if (GameManager.gameOver) return;
        if (pipa == null)
        {
            Debug.LogWarning("Spawner belum punya referensi pipa.");
            return;
        }

        timer += Time.deltaTime;

        if (timer >= spawnDelay)
        {
            Debug.Log("SPAWN PIPA");

            GameObject spawnedPipe = Instantiate(
                pipa,
                transform.position,
                Quaternion.identity
            );

            if (usingSceneTemplate)
            {
                spawnedPipe.SetActive(true);
            }

            timer = 0f;
        }
    }
}
