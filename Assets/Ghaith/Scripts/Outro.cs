using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using static UnityEngine.ParticleSystem;


public class OutroPlayer : MonoBehaviour
{

    void Start()
    {

        var videoPlaye = GetComponent<VideoPlayer>();

        videoPlaye.Prepare();
        videoPlaye.Play();
        videoPlaye.loopPointReached += OnLoopPointReached;
    }

    void OnLoopPointReached(VideoPlayer vp)
    {
        SceneManager.LoadScene(0);
    }
}