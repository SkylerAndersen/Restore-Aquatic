using UnityEngine;

public class SharkAI : MonoBehaviour{

    public enum SharkState{
        Hunting, Retreating
    }

    public Transform player;
    private Vector3 offset = new Vector3(0f,-10f,10f);
    public float detectionDistance = 2.5f;

    public float swimSpeed = 5f;
    public float turnSpeed = 7f;

    public float retreatDistance = 50f;

    public SharkAnimation swimming;

    private SharkState currState = SharkState.Hunting;

    private Vector3 retreatDir;

    private void Start(){
        if(swimming == null){
            swimming = GetComponentInChildren<SharkAnimation>();
        }
    }

    public void SetPlayer(Transform playerTransform){
        player = playerTransform;
    }

    private void Update(){
        if (player == null)
            return;
        
        switch (currState){
            case SharkState.Hunting:
                HuntPlayer();
                break;
            case SharkState.Retreating:
                Retreat();
                break;
        }
    }

    private void HuntPlayer(){
        //find player
        Vector3 direction = player.position - transform.position + offset;

        //turn towards player
        if(direction.sqrMagnitude > 0.001f){
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation,targetRotation,turnSpeed*Time.deltaTime);
        }

        //distance to player
        float distance = Vector3.Distance(transform.position, player.position+offset);

        //retreat when condition met
        if (distance <= detectionDistance){
        //TODO : implment player hidden state, check for said state to retreat, else attack and end game
            StartRetreat();
            return;
        }

        //swim towards player
        transform.position = Vector3.MoveTowards(transform.position, player.position+offset, swimSpeed * Time.deltaTime);

        if (swimming != null)
            swimming.SetSwimmingSettings(1.5f,0.12f);
    }
    private void StartRetreat(){
        currState = SharkState.Retreating;

        //calc direction to leave
        retreatDir = transform.position - player.position + offset;
        if (retreatDir.sqrMagnitude < 0.001f){
            retreatDir = -transform.forward;
        }

        retreatDir.Normalize();

        Debug.Log("Retreating");

    }
    private void Retreat(){
        //turn towards retreat direction
        Quaternion targetRotation = Quaternion.LookRotation(retreatDir);
        transform.rotation = Quaternion.Slerp( transform.rotation, targetRotation, turnSpeed*Time.deltaTime);

        //swim faster away
        transform.position += retreatDir * swimSpeed * Time.deltaTime;
        if(swimming != null)
            swimming.SetSwimmingSettings(2.2f,0.16f);

        //destroy when out of range
        float distance = Vector3.Distance( transform.position, player.position+offset);
        if(distance >= retreatDistance){
            Debug.Log("Shark retreated out of range, despawn");
            Destroy(gameObject);
        }
    }
}