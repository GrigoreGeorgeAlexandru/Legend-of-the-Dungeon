using System.Transactions;

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knockback : MonoBehaviour
{
    public float thrust;
    public float timer;
    public float damage;

    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

   private void OnTriggerEnter2D(Collider2D other) {
        

        if(other.CompareTag("breakable")&& this.gameObject.CompareTag("Player")){
            other.GetComponent<PotBreaking>().Smash();
        }
    



        if(other.gameObject.CompareTag("enemies")||other.gameObject.CompareTag("Player")){
            Rigidbody2D hit = other.GetComponent<Rigidbody2D>();
            if(hit !=null){

                    Vector2 difference= hit.transform.position - transform.position;
                difference= difference.normalized* thrust;
                hit.AddForce(difference,ForceMode2D.Impulse);

                if(other.gameObject.CompareTag("enemies") && other.isTrigger)
                {hit.GetComponent<Enemy>().currentState = EnemyState.stagger;
                other.GetComponent<Enemy>().Knock(hit, timer,damage);
             
                }

                if(other.gameObject.CompareTag("Player"))
                if(hit.GetComponent<PlayerMovement>().currentState != PlayerState.stagger)
                {hit.GetComponent<PlayerMovement>().currentState = PlayerState.stagger;
                other.GetComponent<PlayerMovement>().Knockb( timer,damage);
             
                }


            
                
                



            }
             



        }
    }



}
