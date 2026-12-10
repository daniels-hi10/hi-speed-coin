using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public Player player;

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
}

/* public class Antic : Coin
{
    public GameObject anticoin;

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject CollidedObject = other.gameObject;
        if (CollidedObject.CompareTag("Player"))
        {
            Teleport();
            Player.Score--;
            player.UpScore();
            Debug.Log("spawn anticoin in new location");
        }
    }
} */

//private float SpawnTimer;
//private int Spawns;
    /* private void Start()
    {
        SpawnTimer = 4f;
    }

    public override void Teleport()
    {
        base.Teleport();
    }

    private void Update()
    {
        SpawnTimer -= Time.deltaTime;
        if (SpawnTimer <= 0)
        {
            Spawn();
            SpawnTimer = 4f;
        }
    } */
    /* void Spawn()
    {
        float Xspawn = Random.Range(-6f, 6f);
        float Yspawn = Random.Range(-2.5f, 2.5f);
        Instantiate(anticoin, new Vector3(Xspawn, Yspawn, 0f), Quaternion.identity);
    } */

 
