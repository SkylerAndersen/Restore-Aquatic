using UnityEngine;

[RequireComponent(typeof(MeshFilter))]

public class SharkAnimation : MonoBehaviour{
    
    [Header("Mesh Direction")]
    public float headPosZ = 1f;
    public float tailPosZ = -1f;

    [Range(0.1f,5f)]
    public float swimFreq = 1.5f;

    [Range(0f,1f)]
    public float swimAmp = 0.12f;

    [Range(1f,4f)]
    public float waveCycle = 1.5f;

    [Range(0f,1f)]
    public float tailStart = 0.15f;

    private MeshFilter meshFilter;
    private Mesh animatedMesh;

    private Vector3[] originalVertices;
    private Vector3[] animatedVertices;

    private void Awake(){
        meshFilter = GetComponent<MeshFilter>();

        animatedMesh = meshFilter.mesh;
        animatedMesh.MarkDynamic();

        originalVertices = animatedMesh.vertices;
        animatedVertices = new Vector3[originalVertices.Length];

    }

    private void LateUpdate(){
        AnimateShark();
    }

    private void AnimateShark(){
        float time = Time.time * swimFreq;

        for(int i = 0; i<originalVertices.Length; i++){
            Vector3 vertex = originalVertices[i];

            //calc current pos and movement weights
            float progress = Mathf.InverseLerp(
                headPosZ, tailPosZ, vertex.z
            );

            float tailWeight = Mathf.SmoothStep(
                0f, 1f, Mathf.InverseLerp(
                    tailStart, 1f, progress
                )
            );

            float wave = Mathf.Sin( time * Mathf.PI * 2f - progress * waveCycle * Mathf.PI * 2f);

            //sideways body movement
            float displacement = wave * swimAmp * tailWeight;

            vertex.x = originalVertices[i].x + displacement;

            animatedVertices[i] = vertex;
        }

        //apply movements and updates
        animatedMesh.vertices = animatedVertices;
        animatedMesh.RecalculateNormals();
        animatedMesh.RecalculateBounds();

    }

    //update value functions
    public void SetSwimmingSettings(float speed, float amp){
        swimFreq = speed;
        swimAmp = amp;
    }

    private void OnDestroy(){
        if (animatedMesh != null){
            Destroy(animatedMesh);
        }
    }

}

