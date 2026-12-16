using UnityEngine;
using System.Collections;


public class SharkSpawner : MonoBehaviour{
    public GameObject sharkPreFab;

    public float spawnInterval = 60f;
    public float spawnDistance = 100f;

    private GameObject currShark;
    private Transform player;

    private void Start(){
        //find cam since true player object has offset position data and start coroutine
        GameObject playerObject = GameObject.FindWithTag("MainCamera");
        if (playerObject != null){
            player = playerObject.transform;
        }else{
            Debug.LogError("Player GameObject not found");
            return;
        }
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop(){
        while(true){
            yield return new WaitForSeconds(spawnInterval);
            //check player object and curr shark status
            if (player == null)
                yield break;
            if (currShark == null){
                SpawnShark();
            }
            //wait for shark despawn to restart coroutine
            yield return new WaitUntil(
                () => currShark == null
            );
            Debug.Log("Shark despawn noticed, restarting timer");

        }
    }

    private void SpawnShark(){

        //chooses random spot away from player within sight range
        float randAngle = (Random.Range(-55f,55f)) * Mathf.Deg2Rad;
        Vector3 randomDir = new Vector3(Mathf.Sin(randAngle), 0f, Mathf.Cos(randAngle));

        Vector3 spawnPos = player.position + randomDir * spawnDistance;

        Vector3 directionToPlayer = player.position - spawnPos;

        Quaternion spawnRotation = Quaternion.LookRotation(directionToPlayer);

        currShark = Instantiate(sharkPreFab, spawnPos, spawnRotation);
        Debug.Log("New shark spawned");

        SharkAI shark = currShark.GetComponent<SharkAI>();
        shark.SetPlayer(player);
    }
}