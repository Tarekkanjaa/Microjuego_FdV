using UnityEngine;
using UnityEngine.UI;

public class Bullet : MonoBehaviour
{
    public float speed = 10f;
    public float maxLifeTime = 3f;
    public Vector3 targetVector;

    public GameObject miniAsteroidPrefab;
    public float fragmentSpeed = 3f;
    public float separationAngle = 30f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, maxLifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed * targetVector * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Enemy"))
        {
            Vector3 hitPosition = collision.transform.position;
            SpawnFragments(hitPosition, targetVector);
            IncreaseScore();
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("MiniAsteroid"))
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
            IncreaseScore();
        }
    }

    private void SpawnFragments(Vector3 position, Vector3 baseDirection)
    {
        baseDirection.Normalize();

        Vector3 dir1 = Quaternion.Euler(0, 0, separationAngle) * baseDirection;
        Vector3 dir2 = Quaternion.Euler(0, 0, -separationAngle) * baseDirection;


        GameObject frag1 = Instantiate(miniAsteroidPrefab, position, Quaternion.identity);
        GameObject frag2 = Instantiate(miniAsteroidPrefab, position, Quaternion.identity);

        frag1.GetComponent<Rigidbody>().linearVelocity = dir1 * fragmentSpeed;
        frag2.GetComponent<Rigidbody>().linearVelocity = dir2 * fragmentSpeed;
    }

    private void IncreaseScore()
    {
        Player.SCORE++;
        Debug.Log(Player.SCORE);
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        GameObject go = GameObject.FindGameObjectWithTag("UI");
        go.GetComponent<Text>().text = "Puntos : " + Player.SCORE;
    }
}
