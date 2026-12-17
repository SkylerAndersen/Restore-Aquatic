using System.Numerics;
using UnityEngine;

public class CharacterFollow : MonoBehaviour
{
    [SerializeField] public Transform player;
    [SerializeField] public GameObject sharkSpawnerManager;
    private SharkSpawner sharkSpawner;
    private Transform shark;
    [SerializeField] public float x;
    [SerializeField] public float y;
    [SerializeField] public float z;
    [SerializeField] public float first;
    [SerializeField] public float second;
    [SerializeField] public float third;
    [SerializeField] public float follow_speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sharkSpawner = sharkSpawnerManager.GetComponent<SharkSpawner>();
        transform.rotation = UnityEngine.Quaternion.Euler(first, second, third);
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (player == null) return;

        // normal look angle calculations
        UnityEngine.Vector3 target_pos = new UnityEngine.Vector3(player.position.x + x, player.position.y + y, player.position.z + z);
        float blend = 1f - Mathf.Exp(-follow_speed * Time.deltaTime);
        transform.position = UnityEngine.Vector3.Lerp(transform.position, target_pos, blend);

        // if there is a shark and it is within 45 degrees, we want to aim the camera towards the shark
        shark = sharkSpawner.currShark == null ? null : sharkSpawner.currShark.GetComponent<Transform>();
        if (shark == null)
        {
            transform.rotation = UnityEngine.Quaternion.Euler(first, second, third);
            return;
        }
        UnityEngine.Vector3 displacement = new UnityEngine.Vector3(shark.position.x - player.position.x, 0f, shark.position.z - player.position.z);
        displacement = displacement.normalized;
        UnityEngine.Vector3 referenceAngle = new UnityEngine.Vector3(0f, 0f, 1f);
        float dotProduct = referenceAngle.x * displacement.x + referenceAngle.y * displacement.y + referenceAngle.z * displacement.z;
        bool canSeeShark = dotProduct >= Mathf.Cos(0.79f);

        // if we can see the shark, aim towards it
        if (canSeeShark)
        {
            UnityEngine.Vector3 target_rot = UnityEngine.Quaternion.LookRotation(displacement).eulerAngles;
            target_rot.x += 25f;
            UnityEngine.Vector3 progress = UnityEngine.Vector3.Lerp(transform.rotation.eulerAngles, target_rot, blend);
            transform.rotation = UnityEngine.Quaternion.Euler(progress.x, progress.y, progress.z);
        }
    }
}
