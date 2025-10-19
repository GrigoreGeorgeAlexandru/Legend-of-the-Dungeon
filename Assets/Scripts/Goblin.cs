using System.Collections;
using System.Collections.Generic;
using UnityEngine;





public class Goblin : Enemy


{
    private Rigidbody2D rigidbody;
    public Transform target;
public float chaseRadius;
public float atkRadius;
public Transform homePosition;



    private void Awake(){
            health=maxHealth.initialValue;



    }
    // Start is called before the first frame update
    void Start()
    {
        rigidbody =GetComponent<Rigidbody2D>();
        target = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        CheckDistance();
        
    }

    void CheckDistance(){
        if(Vector3.Distance(target.position,transform.position) <= chaseRadius &&Vector3.Distance(target.position,transform.position)> atkRadius )
        {
            if(currentState == EnemyState.idle || currentState == EnemyState.walk&&currentState != EnemyState.stagger){
            Vector3 move = Vector3.MoveTowards(transform.position,target.position,speed*Time.deltaTime);
            rigidbody.MovePosition(move);
            ChangeState(EnemyState.walk);

            }
        }

    }

    private void ChangeState(EnemyState newState){
        if(currentState != newState){
            currentState= newState;
        }


    }


}
