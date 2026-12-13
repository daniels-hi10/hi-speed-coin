using UnityEngine;

public class SlothCoin : Coin
{
    public float SpawnTimer;
    public float SlothTimer;
    public GameObject slothcoin;
    public Coin coin;
    public SpriteRenderer sr;
    public bool CanSpawn;
    public bool Contacted;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Setup()
    {
        base.Setup();
        Teleport();
        SpawnTimer = 6f;
        SlothTimer = 3f;
        coin = GameObject.FindWithTag("Collectible").GetComponent<Coin>();
        sr = GetComponent<SpriteRenderer>();
        sr.enabled = false;
        CanSpawn = false;
        Contacted = true;
    }

    // Update is called once per frame
    public override void OnCollect()
    {
        if (Contacted == false)
        {
            Teleport();
            CanSpawn = false;
            Contacted = true;
            SpawnTimer = 6f;
            SlothTimer = 3f;
            Debug.Log(SlothTimer);
            player.UpScore();
            AntiPellet.Speed = 3f;
            sr.enabled = false;
            coinSound.Play();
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
        SlothTimer -= Time.deltaTime;

        if (SpawnTimer <= 0)
        {
            CanSpawn = true;
            Contacted = false;
            sr.enabled = true;
        }
        
        if (SlothTimer <= 0)
        {
            AntiPellet.Speed = 7f;
        }
    }
}
