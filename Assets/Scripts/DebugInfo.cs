using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DebugInfo : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        if (SystemInfo.supports2DArrayTextures) print("Texture Arrays supported");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
