using UnityEngine;

public class Coin : MonoBehaviour
{
    public Player player;
    public AudioSource coinSound;
    // private GameObject redCoin;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Setup();
    }

    void Update()
    {
        Instanti();
    }

    public virtual void Instanti()
    {
        
    }
    
    public virtual void Setup()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
        //redCoin = GameObject.Find("Hazard").GetComponent<GameObject>();
    }

    public virtual void Teleport()
    {
        float Range = 5f;
        float Xspawn = Random.Range(-6f, 6f);
        float Yspawn = Random.Range(-2.5f, 2.5f); 
        float Distance = Vector2.Distance(new Vector2(Xspawn,Yspawn), player.transform.position);

        while (Distance < Range)
        {
            Debug.Log("X: " + Time.time);
            Xspawn = Random.Range(-6f, 6f);
            Yspawn = Random.Range(-2.5f, 2.5f);
            Distance = Vector2.Distance(new Vector2(Xspawn,Yspawn), player.transform.position);
        }
        transform.position = new Vector3(Xspawn, Yspawn, 0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject CollidedObject = other.gameObject;
        if (CollidedObject.CompareTag("Player"))
        {
            OnCollect();
        }
    }

    public virtual void OnCollect()
    {
        // nothing
    }
    
    /* public virtual void Spawn()
    {
        float Xspawn = Random.Range(-6f, 6f);
        float Yspawn = Random.Range(-2.5f, 2.5f);
        Instantiate(redCoin, new Vector2(Xspawn, Yspawn), Quaternion.identity);
    } */
}



 
