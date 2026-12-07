using UnityEngine;

public class AntiPellet : Anticoin
{
    public GameObject anticoin;

    public bool HasTeleported;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Setup()
    {
        base.Setup();
        HasTeleported = false;
        // anticoin = GameObject.FindWithTag("Hazard").GetComponent<Anticoin>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
