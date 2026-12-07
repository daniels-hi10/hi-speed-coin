using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.VFX;

public class Anticoin : Coin
{
    public float Timer;
    // public int spawns;
    public Coin coin;
    
    public override void Setup()
    {
        base.Setup();
        Teleport();
        Timer = 1.5f;
        coin = GameObject.FindWithTag("Collectible").GetComponent<Coin>();
    }
    
    public override void OnCollect()
    {
        base.OnCollect();
        base.Teleport();
        Player.Score--;
        player.UpScore();
    }

    void Update()
    {
        Timer -= Time.deltaTime;
        if (Timer <= 0) 
        {
            // Spawn();
            Teleport();
            Timer = 1.5f;
        }
    }
}

public class Pellet : Anticoin
{
    public GameObject anticoin;
    public Rigidbody2D rb;
    public SpriteRenderer sr;

    public override void Setup()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    public override void Teleport()
    {
        
    }
    
    void SpawnPellet()
    {
        
    }
}



// Start is called once before the first execution of Update after the MonoBehaviour is created
// public void GetBumped()
// {
//     float Xspawn = Random.Range(-6f, 6f);
//     float Yspawn = Random.Range(-2.5f, 2.5f);
//     gameObject.transform.position = new Vector3(Xspawn, Yspawn, 0f);
// }
//
/* void Spawn()
{
    float Range = 5f;
    float Xspawn = Random.Range(-6f, 6f);
    float Yspawn = Random.Range(-2.5f, 2.5f);
    float Distance = Vector2.Distance(new Vector2(Xspawn,Yspawn), coin.transform.position);

    while (Distance < Range)
    {
        Debug.Log("X: "+ Time.time);
        Xspawn = Random.Range(-6f, 6f);
        Yspawn = Random.Range(-2.5f, 2.5f);
        Distance = Vector2.Distance(new Vector2(Xspawn,Yspawn), coin.transform.position);
    }

    /* float Xspawn = Random.Range(-6f, 6f);
    float Yspawn = Random.Range(-2.5f, 2.5f);
    Instantiate(anticoin, new Vector3(Distance, 0f), Quaternion.identity); 
    
    putting commented out code just for the sake of declutter */

