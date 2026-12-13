using UnityEngine;

public class Anticoin : Coin
{
    public float Timer;

    public static float PelletCool;
    public AntiPellet pellet;
    public Vector3 pos;
    public int count;
    public AudioSource anticoinSound;
    public AudioClip pelletSound;
    public AudioClip hurtSound;
    public bool CanSpawnSecond;

    public override void Setup()
    {
        base.Setup();
        Teleport();
        
        Timer = 1.5f;
        count = 0;
        pos = transform.position;
        CanSpawnSecond = true;
    }

    public override void OnCollect()
    {
        base.OnCollect();
        Teleport();
        Player.Life--;
        player.UpScore();
        anticoinSound.PlayOneShot(hurtSound);
    }

    void Update()
    {
        Timer -= Time.deltaTime;
        if (Timer <= 0)
        {
            // Spawn();
            Timer = 1.5f;
            Teleport();
            // PelletMovement();
            SpawnRedCoin();
        }

        if (Player.Life <= 10)
        {
            CanSpawnSecond = false;
        }
    }

    public override void Teleport()
    {
        base.Teleport();
        if (count > 0)
        {
            SpawnPellets();
        }

        count++;
    }

    public virtual void SpawnPellets()
    {
        AntiPellet p = Instantiate(pellet, pos, Quaternion.Euler(0, 0, 0));
        anticoinSound.PlayOneShot(pelletSound);
    }

    void SpawnRedCoin()
    {
        if (Player.Life <= 11)
        {
            if (CanSpawnSecond == true)
            {
                float Xspawn = Random.Range(-6f, 6f);
                float Yspawn = Random.Range(-2.5f, 2.5f);
                Instantiate(gameObject, new Vector2(Xspawn, Yspawn), Quaternion.identity);
            }
        }
    }
}