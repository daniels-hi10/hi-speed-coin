using UnityEngine;

public class PointCoin : Coin
{
    public override void OnCollect()
    {
        Teleport();
        Player.Score++;
        player.UpScore();
    }
}
