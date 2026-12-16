using UnityEngine;

public class SharkAI : MonoBehaviour{

    public enum SharkState{
        Hunting, Chasing, Retreating
    }

    public Transform player;
    private Vector3 offset = new Vector3(0f,-10f,10f);
    public float detectionDistance = 20f;
    public float catchDistance = 2f;

    public float swimSpeed = 5f;
    public float chaseSpeed = 4f;
    public float turnSpeed = 7f;

    public float retreatDistance = 50f;

    public SharkAnimation swimming;

    private SharkState currState = SharkState.Hunting;

    private float chaseDur = 10f;
    private float chaseTimer = 0f;

    private Vector3 retreatDir;

    public MenuHandler menuHandler;
    public TrashScore trashScore;
    static public int finalScore;

    private void Start(){
        if(swimming == null){
            swimming = GetComponentInChildren<SharkAnimation>();
        }
        if(menuHandler == null){
            menuHandler = FindAnyObjectByType<MenuHandler>();
        }
        if(trashScore == null){
            trashScore = FindAnyObjectByType<TrashScore>();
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
            case SharkState.Chasing:
                ChasePlayer();
                break;
            case SharkState.Retreating:
                Retreat();
                break;
        }
    }

    private void Movement(Vector3 target, float speed){
        //find player
        Vector3 direction = target - transform.position;

        //turn towards player
        if(direction.sqrMagnitude > 0.001f){
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(transform.rotation,targetRotation,turnSpeed*Time.deltaTime);
        }

        //swim towards player
        transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
    }

    private void HuntPlayer(){
        //find player
        Vector3 target = player.position + offset;

        //distance to player
        float distance = Vector3.Distance(transform.position, target);

        //start chase when condition met
        if (distance <= detectionDistance){
            StartChase();
            return;
        }

        Movement(target, swimSpeed);

        if (swimming != null)
            swimming.SetSwimmingSettings(1.5f,0.12f);
    }
    
    private void StartChase(){
        currState = SharkState.Chasing;
        chaseTimer = 0f;

        Debug.Log("Start chase");
    }

    private void ChasePlayer(){
        //find player
        Vector3 target = player.position + offset;

        //distance to player
        float distance = Vector3.Distance(transform.position, target);

        if (distance <= catchDistance){
            //trigger endgame scene
            finalScore = trashScore.Score;
            enabled = false;
            menuHandler.Endgame();
            return;
        }

        Movement(target,chaseSpeed);

        if (swimming != null)
            swimming.SetSwimmingSettings(2.2f,0.16f);

        //update chase timer
        chaseTimer += Time.deltaTime;

        if (chaseTimer >= chaseDur){
            Debug.Log("Failed chase, start retreat");
            StartRetreat();
        }

    }

    private void StartRetreat(){
        currState = SharkState.Retreating;

        //calc direction to leave
        retreatDir = transform.position - (player.position + offset);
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