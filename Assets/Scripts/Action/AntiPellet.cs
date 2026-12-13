using UnityEngine;

public class AntiPellet : Coin
{
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public static float Speed = 10f;

    public Player target;

    public override void Setup()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        target = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
    }

    void Update()
    {
        AntidoteEffect();
        Vector3 TrackingPos = Vector3.MoveTowards(transform.position, target.transform.position, Speed * Time.fixedDeltaTime);
        rb.linearVelocity = (TrackingPos - transform.position) / Time.fixedDeltaTime;
    }

    void AntidoteEffect()
    {
        if (PelletAntidote.EffectActive == true)
        {
            sr.color = new Color(1f, 0.9037f, 0f, 1f);
        }
        else
        {
            sr.color = Color.red;
        }
    }

    public override void OnCollect()
    {
        if (PelletAntidote.EffectActive == true)
        {
            Player.Score++;
        }
        else
        {
            Player.Score--;
        }
        target.UpScore();
        Destroy(this.gameObject);
    }
}
