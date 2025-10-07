using UnityEngine;
using System.Collections;

public class WerewolfScript : EnemyBase
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        AttackPlayer(); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void AttackPlayer()
    {
        print("Goblin is attacking player");
        //base.AttackPlayer();
    }
}
