using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum EnemyState{
idle,
walk,
attack,
stagger

}

public class Enemy : MonoBehaviour
{
    public EnemyState currentState;
    public FloatValue maxHealth;
    public float health;
    public string enemyName;
    public int atk;
    public float speed;
    
private void TakeDamage(float damage){

    health-= damage;
    if(health<=0)
    {
        this.gameObject.SetActive(false);
        if(this.gameObject.name=="Mega Goblin")
        LevelManager.manager.GameWin();
    }

}

public void Knock(Rigidbody2D enemy,float timer,float damage){
    StartCoroutine(KnockRoutine(enemy,timer));
    TakeDamage(damage);


}

private IEnumerator KnockRoutine (Rigidbody2D enemy,float timer){
    if(enemy != null ){
        yield return new WaitForSeconds(timer);
        enemy.velocity=Vector2.zero;
       currentState=EnemyState.idle;
        enemy.velocity=Vector2.zero;




    }
}
}
