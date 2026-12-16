using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuHandler : MonoBehaviour{

    public void StartTutButton(){
        Debug.Log("starting tutorial");
        SceneManager.LoadScene("TutorialScene");
    }

    public void StartGameButton(){
        Debug.Log("starting game");
        SceneManager.LoadScene("GameScene");
    }

    public void QuitButton(){
        Debug.Log("exit");
        Application.Quit();

        UnityEditor.EditorApplication.isPlaying = false;
    }

    public void Endgame(){
        Debug.Log("endgame");
        SceneManager.LoadScene("EndScene");
    }
}
