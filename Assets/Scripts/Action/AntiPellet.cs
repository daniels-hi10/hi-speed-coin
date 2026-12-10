using JetBrains.Annotations;
using UnityEditor;
using UnityEngine;

public class AntiPellet : Coin
{
    public Anticoin anticoin;
    public Rigidbody2D rb;
    public SpriteRenderer sr; // need it later for scripts

    public Vector3 pos;


    // public float DistToPlayer;

    public override void Setup()
    {
        base.Setup();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();

        pos = anticoin.transform.position;
    }

    /* public override void Teleport()
    {
        base.Teleport();
        // anticoin.SpawnPellets();
    } */
    

    public override void Instanti()
    {
        anticoin.transform.position = pos;

        if (pos != anticoin.transform.position)
        {
            // anticoin.SpawnPellets();
            pos = anticoin.transform.position;
        }
    }

    public override void OnCollect()
    {
        base.OnCollect();
        Player.Score--;
        Destroy(gameObject);
    }
}
