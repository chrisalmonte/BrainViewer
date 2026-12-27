using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrainPart : MonoBehaviour
{
    public uint partID = 0;
    public Brain brain;
    
    
    private void OnMouseEnter()
    {
        brain.HighlightPart((int)partID);
    }

    private void OnMouseExit()
    {
        brain.Unhighlight();
    }
        
}
