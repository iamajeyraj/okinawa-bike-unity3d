using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoPlayerCallbackScript : MonoBehaviour {
    [SerializeField] VideoPlayer videoPlayer;

    private void Awake() {
        videoPlayer.loopPointReached += VideoPlayer_loopPointReached;
    }

    private void VideoPlayer_loopPointReached(VideoPlayer source) {
        SceneManager.LoadScene("Bike");
    }
}
