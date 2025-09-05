using UnityEngine;
using UnityEngine.Events;

public class VisionCheck : MonoBehaviour
{
    [Header("Vision")]
    public Transform eye;          
    public float viewRange = 30f;
    public float viewAngle = 180f;

    [Header("Player")]
    public BoxCollider playerBox;  
    public LayerMask losMask = ~0; 

    [Header("Events")]
    public bool enableVision = true;
    public UnityEvent OnCatch;

    void Reset()
    {
        eye = transform;
    }

   
    void Start()
    {
        if (!playerBox)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player)
            {
                playerBox = player.GetComponent<BoxCollider>();
                if (!playerBox)
                    Debug.LogWarning("VisionCheck: 'Player' found but no BoxCollider on it. Add a BoxCollider to the Player.");
            }
            else
            {
                Debug.LogWarning("VisionCheck: No GameObject with tag 'Player' found. Tag your player as 'Player'.");
            }
        }

        if (!eye) eye = transform; 
    }

    void Update()
    {
        if (!enableVision || !eye || !playerBox) return;
        if (!playerBox.enabled) return; 

        Vector3 target = playerBox.bounds.center;
        Vector3 dir = target - eye.position;
        float dist = dir.magnitude;
        if (dist > viewRange) return;

        if (Vector3.Angle(eye.forward, dir) > viewAngle * 0.5f) return;

        if (Physics.Raycast(eye.position, dir.normalized, out RaycastHit hit, dist, losMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider == playerBox)
            {
                OnCatch?.Invoke();
                enableVision = false; 
            }
        }
    }
}
