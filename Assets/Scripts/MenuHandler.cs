using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuHandler : MonoBehaviour{
    
    public void StartButton(){
        Debug.Log("starting tutorial");
        SceneManager.LoadScene("TutorialScene");
    }

    public void TutorialButton(){
        Debug.Log("starting game");
        SceneManager.LoadScene("GameScene");
    }

    public void QuitButton(){
        Debug.Log("exit");
        Application.Quit();

        UnityEditor.EditorApplication.isPlaying = false;
    }
}
