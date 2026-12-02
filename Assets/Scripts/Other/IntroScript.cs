using System;
using UnityEngine;
using UnityEngine.Video;

public class IntroScript : MonoBehaviour
{
    public class DestroyAfterVideo : MonoBehaviour
    {
        private VideoPlayer videoPlayer;
        private bool hasStartedPlaying = false;

        private void Awake()
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }

        private void Update()
        {
            if (videoPlayer.isPlaying)
            {
                hasStartedPlaying = true;
            }
            else if (hasStartedPlaying)
            {
                Destroy(gameObject);
            }
        }
    }
}
