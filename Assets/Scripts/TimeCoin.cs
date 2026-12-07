using UnityEngine;

public class AddCoin : Coin
{
    public float AddTimer;
    public float SpawnTimer;
    public GameObject timecoin;
    public Coin coin;
    public SpriteRenderer sr;
    public bool CanSpawn;
    public bool Contacted;
    
    public override void Setup()
    {
        base.Setup();
        SpawnTimer = Random.Range(3f, 7f);
        coin = GameObject.FindWithTag("Collectible").GetComponent<Coin>();
        sr = GetComponent<SpriteRenderer>();
        sr.enabled = false;
        CanSpawn = false;
        Contacted = true;
    }
    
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
        
        float Xspawn = Random.Range(-6f, 6f);
        float Yspawn = Random.Range(-2.5f, 2.5f);
        Instantiate(timecoin, new Vector3(Distance, 0f), Quaternion.identity);
    } */
    
    public override void OnCollect()
    {
        if (Contacted == false)
        {
            Teleport();
            CanSpawn = false;
            Contacted = true;
            SpawnTimer = Random.Range(3f, 7f);
            player.UpScore();
            Player.Life = Player.Life + 3f;
            sr.enabled = false;
        }
    }


    public override void Teleport()
    {
        if (CanSpawn == true && Contacted == false)
        {
            float Range = 5f;
            float Xspawn = Random.Range(-6f, 6f);
            float Yspawn = Random.Range(-2.5f, 2.5f);
            float Distance = Vector2.Distance(new Vector2(Xspawn, Yspawn), player.transform.position);

            while (Distance < Range)
            {
                Debug.Log("X: " + Time.time);
                Xspawn = Random.Range(-6f, 6f);
                Yspawn = Random.Range(-2.5f, 2.5f);
                Distance = Vector2.Distance(new Vector2(Xspawn, Yspawn), player.transform.position);
            }

            transform.position = new Vector3(Xspawn, Yspawn, 0f);
        }
    }


    void Update()
    {
        SpawnTimer -= Time.deltaTime;
        if (SpawnTimer <= 0)
        {
            CanSpawn = true;
            Contacted = false;
            sr.enabled = true;
        }
    }
}
