using UnityEngine;
using System.Collections;

public class EnemyBase : MonoBehaviour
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

    public virtual void AttackPlayer()
    {
        print("Enemy is attacking player");
    }
}
