using UnityEngine;

public class PelletAntidote : Coin
{
    public float SpawnTimer;
    public GameObject antidote;
    public SpriteRenderer sr;
    public bool CanSpawn;
    public bool Contacted;
    public float AntidoteTime;
    public static bool EffectActive;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Setup()
    {
        base.Setup();
        Teleport();
        SpawnTimer = Random.Range(3f, 7f);
        // coin = GameObject.FindWithTag("Collectible").GetComponent<Coin>();
        sr = GetComponent<SpriteRenderer>();
        sr.enabled = false;
        CanSpawn = false;
        Contacted = true;
        EffectActive = false;
    }

    // Update is called once per frame
    public override void OnCollect()
    {
        if (Contacted == false)
        {
            Teleport();
            CanSpawn = false;
            Contacted = true;
            SpawnTimer = 7.5f;
            AntidoteEffect();
            // player.UpScore();
            // Player.Life = Player.Life + 3f;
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

    void AntidoteEffect()
    {
        EffectActive = true;
        AntidoteTime = 3f;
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

        if (EffectActive == true)
        {
            AntidoteTime -= Time.deltaTime;
            if (AntidoteTime <= 0)
            {
                EffectActive = false;
            }
        }
    }
}
