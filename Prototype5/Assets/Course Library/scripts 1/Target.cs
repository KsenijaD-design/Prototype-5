using UnityEngine;

public class Target : MonoBehaviour
{
    private Rigidbody targetRb;

    public float minSpeed;
    public float maxSpeed;
    public float maxTorque;
    public float xRange;
    public float ySpawnPos;
    private GameManager gameManager;

    public int pointValue;
    public ParticleSystem ps;

    

    private void OnTriggerEnter(Collider other)
    {
        
        Destroy(gameObject);
        
        if (!gameObject.CompareTag("Bad") && gameManager.IsGameActive)
        {
            gameManager.UpdateLives(-1);
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetRb = GetComponent<Rigidbody>();
        targetRb.AddForce(RandomForce(), ForceMode.Impulse);
        targetRb.AddTorque(RandomTorque(), RandomTorque(), RandomTorque(), ForceMode.Impulse);
        transform.position = RandomSpawnPos();
        gameManager = GameObject.Find("Game Manager").GetComponent<GameManager>();
        
    }
    public void DestroyTarget() 
    { 
        if (gameManager.IsGameActive) 
        { 
            Destroy(gameObject); 
            Instantiate(ps, transform.position, 
                ps.transform.rotation); 
            gameManager.UpdateScore(pointValue); 
        } 
    } 


    // Update is called once per frame
    void Update()
    {
        
    }

    Vector3 RandomForce()
    {
        return Vector3.up * Random.Range(minSpeed, maxSpeed);
    }

    float RandomTorque()
    {
        return Random.Range(-maxTorque, maxTorque);
    }

    Vector3 RandomSpawnPos()
    {
        return new Vector3(Random.Range(-xRange, xRange), ySpawnPos);
    }
}
