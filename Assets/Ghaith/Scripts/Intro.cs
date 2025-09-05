using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;
using static UnityEngine.ParticleSystem;


public class IntroPlayer : MonoBehaviour
{

    void Start()
    {

        var videoPlayer = GetComponent<VideoPlayer>();

        videoPlayer.Prepare();
        videoPlayer.Play();
        videoPlayer.loopPointReached += OnLoopPointReached;
    }

    void OnLoopPointReached(VideoPlayer vp)
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}