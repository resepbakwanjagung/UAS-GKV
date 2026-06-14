using UnityEngine;

public class pipa : MonoBehaviour
{
    public float speed = 3f;

    void Start()
    {
        float randomY = Random.Range(-1.72f, 1.41f);

        transform.position = new Vector2(
            transform.position.x,
            randomY
        );
    }

    void Update()
    {
        if (GameManager.gameOver) return;

        transform.Translate(
            Vector2.left * speed * GameManager.PipeSpeedMultiplier * Time.deltaTime
        );

        if (transform.position.x < -20f)
        {
            Destroy(gameObject);
        }
    }
}
