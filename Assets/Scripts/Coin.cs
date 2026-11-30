using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public Player player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
    }

    public virtual void Teleport()
    {
        float Xspawn = Random.Range(-6f, 6f);
        float Yspawn = Random.Range(-2.5f, 2.5f);
        transform.position = new Vector3(Xspawn, Yspawn, 0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject CollidedObject = other.gameObject;
        if (CollidedObject.CompareTag("Player"))
        {
            Teleport();
            Player.Score++;
            player.UpScore();
        }
    }
}

public class Antic : Coin
{
    public float Timer;
    public int Spawns;
    public GameObject anticoin;

    private void Start()
    {
        Timer = 4f;
    }

    public override void Teleport()
    {
        base.Teleport();
    }

    private void Update()
    {
        Timer -= Time.deltaTime;
        if (Timer <= 0)
        {
            Spawn();
            Timer = 4f;
        }
    }
    void Spawn()
    {
        float Xspawn = Random.Range(-6f, 6f);
        float Yspawn = Random.Range(-2.5f, 2.5f);
        Instantiate(anticoin, new Vector3(Xspawn, Yspawn, 0f), Quaternion.identity);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        GameObject CollidedObject = other.gameObject;
        if (CollidedObject.CompareTag("Player"))
        {
            Teleport();
            Player.Score--;
            player.UpScore();
        }
    }
}
