using UnityEngine;

public class AntiPellet : Coin
{
    public Rigidbody2D rb;
    public SpriteRenderer sr;
    public static float Speed = 7f;

    public Player target;
    public AudioSource source;
    public AudioClip gainPoint;
    public AudioClip losePoint;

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
            if (source != null && gainPoint != null) 
                source.PlayOneShot(gainPoint);
        }
        else
        {
            Player.Score--; 
            if (source != null && losePoint != null)
                source.PlayOneShot(losePoint);
        }
        target.UpScore();
        Destroy(this.gameObject);
    }
}
