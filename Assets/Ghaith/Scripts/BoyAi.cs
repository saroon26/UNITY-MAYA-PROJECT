using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyEncounter : MonoBehaviour
{
    [Header("Setup")]
    public Animator doorAnimator;       
    public Transform aiSpawnPoint;      
    public GameObject aiPrefab;         

    [Header("Timing")]
    public float spawnDelay = 1f;       
    public float scanTime = 5f;         
    public float despawnDelay = 1f;     

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip footstepsClip;
    public AudioClip doorOpenClip;
    public AudioClip doorCloseClip;

    GameObject liveAI;

    public void TriggerEncounter()
    {
        StartCoroutine(EncounterRoutine());
    }

    IEnumerator EncounterRoutine()
    {
        
        if (audioSource && footstepsClip) audioSource.PlayOneShot(footstepsClip);
        
        

        yield return new WaitForSeconds(spawnDelay);

        
        liveAI = Instantiate(aiPrefab, aiSpawnPoint.position, aiSpawnPoint.rotation);
        if (audioSource && doorOpenClip) audioSource.PlayOneShot(doorOpenClip);
        if (doorAnimator) doorAnimator.SetTrigger("Open");

        
        var vision = liveAI.GetComponent<VisionCheck>();
        if (vision)
        {
            vision.enableVision = true;
            vision.OnCatch.AddListener(() => StartCoroutine(EndEarly(vision)));
        }

        
        yield return new WaitForSeconds(scanTime);

       
        if (doorAnimator) doorAnimator.SetTrigger("Close");
        if (audioSource && doorCloseClip) audioSource.PlayOneShot(doorCloseClip);

        yield return new WaitForSeconds(despawnDelay);
        if (liveAI) Destroy(liveAI);
    }

    IEnumerator EndEarly(VisionCheck vision)
    {
        
        if (vision) vision.enableVision = false;

        yield return new WaitForSeconds(despawnDelay);
        if (liveAI) Destroy(liveAI);


        SceneManager.LoadScene(2);
        // Call lose screen or game over here
    }
}
