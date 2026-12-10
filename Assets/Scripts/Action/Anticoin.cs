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
        Player.Life--;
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
            // PelletMovement();
        }
    }
    
    /* public void SpawnPellets()
    {
        AntiPellet t = Instantiate(topPellet, pos, Quaternion.identity);
        AntiPellet cL = Instantiate(centerPelletLeft, pos, Quaternion.identity);
        AntiPellet cR = Instantiate(centerPelletRight, pos, Quaternion.identity);
        AntiPellet b = Instantiate(bottomPellet, pos, Quaternion.identity);

        t.rb.linearVelocity = new Vector2(0, 1);
        cL.rb.linearVelocity = new Vector2(-1, 0);
        cR.rb.linearVelocity = new Vector2(1, 0);
        b.rb.linearVelocity = new Vector2(0, -1);
    } */
}

/* public class Pellet : Anticoin
{
    public GameObject anticoin;
    public Rigidbody2D rb;
    public SpriteRenderer sr;

    public Vector2 pos;

    public GameObject topPellet;
    public GameObject centerPelletLeft;
    public GameObject centerPelletRight;
    public GameObject bottomPellet;

    // public float DistToPlayer;

    public override void Setup()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        
        pos = anticoin.transform.position;
    }

    public override void Teleport()
    {
        base.Teleport();
        SpawnPellets();
    }
    
    void SpawnPellets()
    {
        Instantiate(topPellet, pos, Quaternion.identity);
        Instantiate(centerPelletLeft, pos, Quaternion.identity);
        Instantiate(centerPelletRight, pos, Quaternion.identity);
        Instantiate(bottomPellet, pos, Quaternion.identity);
    }

    public override void PelletMovement()
    {
        
    }
} */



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

