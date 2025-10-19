using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum PlayerState
{
    walk,
    attack,
    interact,
    stagger,
    idle
}


public class PlayerMovement : MonoBehaviour
{
    public float speed;
    private Rigidbody2D rigidbody;
    private Vector3 changepos;
    private Animator animator;
    public PlayerState currentState;
    public FloatValue currentHealth;
    public SignalSender playerHealthSignal;



    // Start is called before the first frame update
    void Start()
    {
        currentState = PlayerState.walk;

        rigidbody = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        animator.SetFloat("moveX", 0);
        animator.SetFloat("moveY", -1);


    }

    // Update is called once per frame
    void Update()
    {
        changepos = Vector3.zero;
        changepos.x = Input.GetAxisRaw("Horizontal") ;
        changepos.y = Input.GetAxisRaw("Vertical") ;
        changepos.Normalize();
        changepos.x = changepos.x * Time.deltaTime * speed;
        changepos.y = changepos.y * Time.deltaTime * speed;
        if (Input.GetButtonDown("Attack") && currentState != PlayerState.attack && currentState!=PlayerState.stagger)
        {
            StartCoroutine(AttackRoutine());
        }
        else if (currentState == PlayerState.walk||currentState == PlayerState.idle)
        {

            if (changepos != Vector3.zero)
            {   
                transform.Translate(new Vector3(changepos.x, changepos.y));
                if(changepos.x>0)
                changepos.x=1;
                if(changepos.x<0)
                changepos.x=-1;
                if(changepos.y>0)
                changepos.y=1;
                if(changepos.y<0)
                changepos.y=-1;
                animator.SetFloat("moveX", changepos.x);
                animator.SetFloat("moveY", changepos.y);
                animator.SetBool("moving", true);

            }
            else
            {
                animator.SetBool("moving", false);
            }
        }

    }

    private IEnumerator AttackRoutine()
    {
        animator.SetBool("attacking", true);
        currentState = PlayerState.attack;
        yield return null;
        animator.SetBool("attacking", false);
        yield return new WaitForSeconds(0.15f);
        currentState = PlayerState.walk;


    }


    public void Knockb(float timer, float damage){
         currentHealth.RuntimeValue-=damage;
         playerHealthSignal.Raise();
        if(currentHealth.RuntimeValue>0){
            
           StartCoroutine(KnockRoutine(timer));

        } else {

            this.gameObject.SetActive(false);
            
            LevelManager.manager.GameOver();
             currentHealth.RuntimeValue= currentHealth.initialValue;
        }
       
    }

    private IEnumerator KnockRoutine (float timer){
    if(rigidbody != null ){
        yield return new WaitForSeconds(timer);
        rigidbody.velocity=Vector2.zero;
       currentState=PlayerState.idle;
          rigidbody.velocity=Vector2.zero;



    }
}


}
