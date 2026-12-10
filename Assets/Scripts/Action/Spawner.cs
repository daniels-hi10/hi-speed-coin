/* using UnityEngine;

public class Spawner : MonoBehaviour
{
    // extremely barebones spawner
    public Player player;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
    }
}

public class CoinType
{
    public virtual void Setup()
    {
        
    }
    public virtual void OnCollect()
    {
        
    }
}

public class AntiCoin : CoinType
{
    public GameObject anticoin;

    public override void Setup()
    {
        anticoin = GameObject.Find("Hazard");
    }
}

public class SlowCoin : CoinType
{
    public GameObject slowcoin;

    public override void Setup()
    {
        slowcoin = GameObject.Find("Sloth");
    }
}

public class TimeCoin : CoinType
{
    public GameObject timecoin;
    
    public override void Setup()
    {
        timecoin = GameObject.Find("TimeCoin");
    }
}


/*
    // private GameObject SpawnedAnticoin;
    // Update is called once per frame
    
    /* Vector2 CoinPos()
    {
        float xPos = Random.Range(-6f, 6f);
        float yPos = Random.Range(-2.5f, 2.5f);
        return new Vector2(xPos, yPos);
    }
    
    public virtual void Spawn()
    {
        if (SpawnedAnticoin != null)
        {
            return;
        }
        
        float xPos = Random.Range(-6f, 6f);
        float yPos = Random.Range(-2.5f, 2.5f);
        Vector3 pos = new Vector3(xPos, yPos, 0);
        
        SpawnedAnticoin = Instantiate(anticoin, pos, Quaternion.identity); */
/* public virtual void Instant()
{
    bool hasRanOnce = false;
    bool hasRanTwice = false;
    float Xspawn = Random.Range(-6f, 6f);
    float Yspawn = Random.Range(-2.5f, 2.5f);

    if (Player.Score == 20 && hasRanOnce == false)
    {
        Spawn();
        hasRanOnce = true;
    }

    if (Player.Score == 50 && hasRanTwice == false)
    {
        Spawn();
        hasRanTwice = true;
    }
} */