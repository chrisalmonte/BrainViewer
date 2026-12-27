using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using UnityEngine.Video;

public class BackgroundPlayer : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<VideoPlayer>().url = Path.Combine(Application.streamingAssetsPath, "bg.mp4");
        GetComponent<VideoPlayer>().Play();
    }

   
}
