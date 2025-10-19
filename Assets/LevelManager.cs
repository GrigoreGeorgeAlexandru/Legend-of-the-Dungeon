using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public static LevelManager manager;

    public GameObject deathScreen;
    public GameObject winScreen;

    private void Awake(){
        manager = this;



    } 

    public void GameOver(){
        deathScreen.SetActive(true);


    }

    public void GameWin(){
        winScreen.SetActive(true);


    }

    public void ReplayGame(string name){
        SceneManager.LoadScene(name);

    }


   
}
