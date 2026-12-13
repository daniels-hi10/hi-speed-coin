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

    public override void Setup()
    {
        base.Setup();
        Teleport();
        
        Timer = 1.5f;
        count = 0;
        pos = transform.position;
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
}