using System.Collections;
using UnityEngine;
using UnityEngine.Video;

public class IntroScript : MonoBehaviour
{
    public VideoPlayer firstVideoToPlay;
    public VideoPlayer nextVideoToPlay;
    public VideoPlayer nextNextVideoToPlay;
    
    public void Start()
    {
        Time.timeScale = 0;
        StartCoroutine(DestroyIntro());
    }

    public IEnumerator DestroyIntro()
    {
        firstVideoToPlay.Play();
       yield return new WaitForSecondsRealtime(7f);
       Destroy(firstVideoToPlay.gameObject);
       nextVideoToPlay.Play();
       yield return new WaitForSecondsRealtime(5f);
       Destroy(nextVideoToPlay.gameObject);
       nextNextVideoToPlay.Play();
       yield return new WaitForSecondsRealtime(7f);
       Destroy(nextNextVideoToPlay.gameObject);
       Time.timeScale = 1;
    }
}
