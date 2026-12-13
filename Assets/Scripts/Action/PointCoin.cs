using UnityEngine;

public class PointCoin : Coin
{
    public override void Setup()
    {
        base.Setup();
        Teleport();
    }
    public override void OnCollect()
    {
        Teleport();
        Player.Score++;
        player.UpScore();
        coinSound.Play();
    }
}
