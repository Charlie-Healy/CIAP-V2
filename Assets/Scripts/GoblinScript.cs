using UnityEngine;

public class GoblinScript : EnemyBase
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
        print("Werewolf is attacking player");
        //base.AttackPlayer();
    }
}
