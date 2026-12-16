using UnityEngine;

public class EndGameScore : MonoBehaviour{

    [SerializeField] private TMPro.TMP_Text finalScoreLabel;

    void Start(){

        finalScoreLabel.SetText("{0}", SharkAI.finalScore);
    }

}
