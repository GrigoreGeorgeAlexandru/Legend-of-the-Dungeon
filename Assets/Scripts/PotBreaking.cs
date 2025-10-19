using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotBreaking : MonoBehaviour
{
    private Animator anima;


    // Start is called before the first frame update
    void Start()
    { anima=GetComponent<Animator>(); 

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Smash(){
        anima.SetBool("smash",true);
        StartCoroutine(breakRoutine());
    }


IEnumerator breakRoutine(){
yield return new WaitForSeconds(0.3f);
this.gameObject.SetActive(false);


}


}
