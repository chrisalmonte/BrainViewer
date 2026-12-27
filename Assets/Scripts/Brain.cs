using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Brain : MonoBehaviour
{

    public TextMeshProUGUI
        titleText,
        infoText;

    public TextMeshProUGUI[] buttonTexts;
    public TextAsset brainData;
    public SpriteChanger lockSprite;

    public struct BrainPart
    {
        public string name;
        public string information;
    }

    private BrainPart[] brainParts;
    private Material brainRenderer;
    private bool locked;
    private int
        mouseOverPart = -1,
        currentlyHighlighted = -1;


    private void Start()
    {
        LoadBrainData();
        brainRenderer = GetComponent<Renderer>().material;
        LockHighlight(false);
    }

    
    public void HighlightPart(int partID)
    {
        mouseOverPart = partID;

        if (locked)
            return;

        brainRenderer.SetInt("Vector1_23B40432", 1);
        brainRenderer.SetInt("Vector1_2BBD35D8", partID);

        if (partID < brainParts.Length)
        {
            titleText.text = brainParts[partID].name;
            infoText.text = brainParts[partID].information;
        }

        currentlyHighlighted = partID;
    }

    public void Unhighlight()
    {
        mouseOverPart = -1;

        if (locked)
            return;

        brainRenderer.SetInt("Vector1_23B40432", 0);
        titleText.text = "";
        infoText.text = "";
    }

    private void LoadBrainData()
    {
        string regionKeyword = "#BrainRegion ";

        brainParts = new BrainPart[(brainData.text.Split('#').Length)-1];
        string[] dataLines = brainData.text.Split('\n');
        
        int brainPartIndex = -1;

        for (int i = 0; i < dataLines.Length; i++)
        {
            if (dataLines[i].StartsWith("#"))
            {
                brainPartIndex++;
                brainParts[brainPartIndex].name = dataLines[i].Remove(0, regionKeyword.Length);
            }
            
            else brainParts[brainPartIndex].information += dataLines[i] + '\n';            
        }

        for (int i = 0; i < brainParts.Length; i++)
        {
            buttonTexts[i].text = brainParts[i].name;
        }

        buttonTexts = null;

    }

    public void ShowDivisionTexture(bool show)
    {
        brainRenderer.SetInt("Vector1_8703E064", show ? 0 : 1);
    }

    public void LockHighlight(bool state)
    {
        locked = state;
        lockSprite.gameObject.SetActive(locked);

        if (locked)
            lockSprite.AnimateSprite(0.1f);
    }

    public void ToggleLock()
    {
        if (mouseOverPart < 0)
        {
            if (!locked)
                return;

            else LockHighlight(false);
        }

        else
        {
            LockHighlight(!locked);

            if (mouseOverPart != currentlyHighlighted)
            {
                HighlightPart(mouseOverPart);
                LockHighlight(true);
            }
            
        }
    }
}
